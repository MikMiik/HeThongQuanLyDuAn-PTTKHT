using Microsoft.EntityFrameworkCore;
using QldaApi.Application.Common;
using QldaApi.Domain.Entities;
using QldaApi.Domain.Enums;
using QldaApi.Domain.Exceptions;
using QldaApi.Infrastructure.Persistence;

namespace QldaApi.Application.Subsystems.PartnerContract;

public class ContractService : IContractService
{
    private readonly QldaDbContext _db;

    public ContractService(QldaDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ContractDto>> GetContractsAsync(
        CurrentUserInfo currentUser,
        string? search,
        string? maDuAn,
        string? maNhaThau,
        string? hanHopDong,
        CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var soonThreshold = today.AddDays(30);

        var query = ApplyScope(_db.HopDongs.AsNoTracking(), currentUser)
            .Include(hd => hd.DuAn)
            .Include(hd => hd.NhaThau)
            .Include(hd => hd.HangMucs)
            .Include(hd => hd.GiaiNgans)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            query = query.Where(hd =>
                hd.MaHopDong.ToLower().Contains(keyword) ||
                hd.TenHopDong.ToLower().Contains(keyword));
        }

        if (!string.IsNullOrWhiteSpace(maDuAn))
            query = query.Where(hd => hd.MaDuAn == maDuAn);

        if (!string.IsNullOrWhiteSpace(maNhaThau))
            query = query.Where(hd => hd.MaNhaThau == maNhaThau);

        if (string.Equals(hanHopDong, "SapHetHan", StringComparison.OrdinalIgnoreCase))
            query = query.Where(hd => hd.NgayHetHan >= today && hd.NgayHetHan <= soonThreshold);
        else if (string.Equals(hanHopDong, "QuaHan", StringComparison.OrdinalIgnoreCase))
            query = query.Where(hd => hd.NgayHetHan < today);

        var items = await query
            .OrderByDescending(hd => hd.MaHopDong)
            .ToListAsync(cancellationToken);

        return items.Select(hd => ToDto(hd, today)).ToList();
    }

    public async Task<ContractDto> CreateContractAsync(
        CreateContractRequest request,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var ten = request.TenHopDong.Trim();
        if (string.IsNullOrWhiteSpace(ten))
            throw new DomainValidationException("Contract name is required.", 400);

        if (request.GiaTriHopDong <= 0)
            throw new DomainValidationException("Contract value must be greater than 0.", 400);

        if (request.NgayHetHan < request.NgayKy)
            throw new DomainValidationException("Expiry date must be on or after signing date.", 400);

        var duAn = await _db.DuAns
            .FirstOrDefaultAsync(da => da.MaDuAn == request.MaDuAn, cancellationToken)
            ?? throw new DomainValidationException("Project not found.", 404);

        if (duAn.MaPhong != currentUser.MaPhongBan)
            throw new DomainValidationException("Access denied: project belongs to another department.", 403);

        if (!duAn.ChoPhepLapKeHoachVaKyHD())
            throw new DomainValidationException(
                $"Contracts can only be signed when project is PheDuyet or DangThucHien (current: {duAn.TrangThai}).",
                400);

        var nhaThau = await _db.NhaThaus
            .FirstOrDefaultAsync(nt => nt.MaNhaThau == request.MaNhaThau, cancellationToken)
            ?? throw new DomainValidationException("Contractor not found.", 404);

        var existingTotal = await _db.HopDongs
            .Where(hd => hd.MaDuAn == request.MaDuAn)
            .SumAsync(hd => (decimal?)hd.GiaTriHopDong, cancellationToken) ?? 0m;

        if (existingTotal + request.GiaTriHopDong > duAn.TongVonDuToan)
            throw new DomainValidationException(
                "Total contract value exceeds project total estimated capital (BR-04).",
                400);

        var year = DateTime.UtcNow.Year;
        var prefix = $"HD-{year}-";
        var lastCode = await _db.HopDongs
            .Where(hd => hd.MaHopDong.StartsWith(prefix))
            .OrderByDescending(hd => hd.MaHopDong.Length)
            .ThenByDescending(hd => hd.MaHopDong)
            .Select(hd => hd.MaHopDong)
            .FirstOrDefaultAsync(cancellationToken);

        var entity = new HopDong
        {
            MaHopDong = CodeGenerator.NextYearlyCode("HD", year, lastCode),
            MaDuAn = duAn.MaDuAn,
            MaNhaThau = nhaThau.MaNhaThau,
            TenHopDong = ten,
            GiaTriHopDong = request.GiaTriHopDong,
            NgayKy = request.NgayKy,
            NgayHetHan = request.NgayHetHan,
            DuAn = duAn,
            NhaThau = nhaThau
        };

        _db.HopDongs.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        return ToDto(entity, DateOnly.FromDateTime(DateTime.UtcNow));
    }

    public async Task<ContractDto> UpdateContractAsync(
        string id,
        UpdateContractRequest request,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var entity = await _db.HopDongs
            .Include(hd => hd.DuAn)
            .Include(hd => hd.NhaThau)
            .Include(hd => hd.HangMucs)
            .Include(hd => hd.GiaiNgans)
            .FirstOrDefaultAsync(hd => hd.MaHopDong == id, cancellationToken)
            ?? throw new DomainValidationException("Contract not found.", 404);

        if (entity.DuAn.MaPhong != currentUser.MaPhongBan)
            throw new DomainValidationException("Access denied: project belongs to another department.", 403);

        if (!entity.DuAn.ChoPhepLapKeHoachVaKyHD())
            throw new DomainValidationException(
                $"Contract cannot be updated when project is in status {entity.DuAn.TrangThai}.",
                400);

        var ten = request.TenHopDong.Trim();
        if (string.IsNullOrWhiteSpace(ten))
            throw new DomainValidationException("Contract name is required.", 400);

        if (request.GiaTriHopDong <= 0)
            throw new DomainValidationException("Contract value must be greater than 0.", 400);

        if (request.NgayHetHan < request.NgayKy)
            throw new DomainValidationException("Expiry date must be on or after signing date.", 400);

        var nhaThau = await _db.NhaThaus
            .FirstOrDefaultAsync(nt => nt.MaNhaThau == request.MaNhaThau, cancellationToken)
            ?? throw new DomainValidationException("Contractor not found.", 404);

        var otherContractsTotal = await _db.HopDongs
            .Where(hd => hd.MaDuAn == entity.MaDuAn && hd.MaHopDong != id)
            .SumAsync(hd => (decimal?)hd.GiaTriHopDong, cancellationToken) ?? 0m;

        if (otherContractsTotal + request.GiaTriHopDong > entity.DuAn.TongVonDuToan)
            throw new DomainValidationException(
                "Total contract value exceeds project total estimated capital (BR-04).",
                400);

        var workItemsTotal = entity.HangMucs.Sum(hm => hm.TinhThanhTien());
        if (request.GiaTriHopDong < workItemsTotal)
            throw new DomainValidationException(
                "Contract value cannot be less than total estimated amount of work items (BR-04).",
                400);

        var disbursedTotal = entity.GiaiNgans
            .Where(gn => gn.TrangThai != TrangThaiGiaiNgan.GiaoDichLoi)
            .Sum(gn => gn.SoTienGiaiNgan);
        if (request.GiaTriHopDong < disbursedTotal)
            throw new DomainValidationException(
                "Contract value cannot be less than total non-failed disbursements (BR-04).",
                400);

        entity.MaNhaThau = nhaThau.MaNhaThau;
        entity.NhaThau = nhaThau;
        entity.TenHopDong = ten;
        entity.GiaTriHopDong = request.GiaTriHopDong;
        entity.NgayKy = request.NgayKy;
        entity.NgayHetHan = request.NgayHetHan;

        await _db.SaveChangesAsync(cancellationToken);

        return ToDto(entity, DateOnly.FromDateTime(DateTime.UtcNow));
    }

    public async Task DeleteContractAsync(
        string id,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var entity = await _db.HopDongs
            .Include(hd => hd.DuAn)
            .FirstOrDefaultAsync(hd => hd.MaHopDong == id, cancellationToken)
            ?? throw new DomainValidationException("Contract not found.", 404);

        if (entity.DuAn.MaPhong != currentUser.MaPhongBan)
            throw new DomainValidationException("Access denied: project belongs to another department.", 403);

        var hasWorkItems = await _db.HangMucs.AnyAsync(hm => hm.MaHopDong == id, cancellationToken);
        if (hasWorkItems)
            throw new DomainValidationException("Cannot delete contract that already has work items.", 409);

        var hasDisbursements = await _db.GiaiNgans.AnyAsync(gn => gn.MaHopDong == id, cancellationToken);
        if (hasDisbursements)
            throw new DomainValidationException("Cannot delete contract that already has disbursements.", 409);

        _db.HopDongs.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    private static IQueryable<HopDong> ApplyScope(IQueryable<HopDong> query, CurrentUserInfo user) =>
        user.VaiTro switch
        {
            VaiTroHeThong.LanhDao => query,
            VaiTroHeThong.TruongPhong => query.Where(hd => hd.DuAn.MaPhong == user.MaPhongBan),
            VaiTroHeThong.CanBoDuAn or VaiTroHeThong.ThanhVien =>
                query.Where(hd => hd.DuAn.PhanBos.Any(pb => pb.MaThanhVien == user.MaThanhVien)),
            _ => query.Where(_ => false)
        };

    private static ContractDto ToDto(HopDong hd, DateOnly today)
    {
        var tongHangMuc = hd.HangMucs.Sum(hm => hm.TinhThanhTien());
        var daGiaiNgan = hd.GiaiNgans
            .Where(gn => gn.TrangThai != TrangThaiGiaiNgan.GiaoDichLoi)
            .Sum(gn => gn.SoTienGiaiNgan);
        var conLai = hd.GiaTriHopDong - daGiaiNgan;
        var daysLeft = hd.NgayHetHan.DayNumber - today.DayNumber;

        return new ContractDto(
            hd.MaHopDong,
            hd.MaDuAn,
            hd.DuAn.TenDuAn,
            hd.DuAn.TrangThai,
            hd.MaNhaThau,
            hd.NhaThau.TenNhaThau,
            hd.TenHopDong,
            hd.GiaTriHopDong,
            hd.NgayKy,
            hd.NgayHetHan,
            tongHangMuc,
            daGiaiNgan,
            conLai,
            hd.HangMucs.Count,
            hd.SapHetHan(today),
            hd.NgayHetHan < today,
            daysLeft);
    }
}
