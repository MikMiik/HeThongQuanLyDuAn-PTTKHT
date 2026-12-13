using Microsoft.EntityFrameworkCore;
using QldaApi.Application.Common;
using QldaApi.Application.Subsystems.HR;
using QldaApi.Domain.Entities;
using QldaApi.Domain.Enums;
using QldaApi.Domain.Exceptions;
using QldaApi.Domain.Interfaces;
using QldaApi.Infrastructure.Persistence;

namespace QldaApi.Application.Subsystems.Project;

public class ProjectService : IProjectService
{
    private readonly QldaDbContext _db;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICompletionValidator _completionValidator;

    public ProjectService(
        QldaDbContext db,
        IUnitOfWork unitOfWork,
        ICompletionValidator completionValidator)
    {
        _db = db;
        _unitOfWork = unitOfWork;
        _completionValidator = completionValidator;
    }

    public async Task<IReadOnlyList<ProjectListItemDto>> GetProjectsAsync(
        CurrentUserInfo currentUser,
        string? search,
        string? maChuDauTu,
        int? nam,
        TrangThaiDuAn? trangThai,
        CancellationToken cancellationToken = default)
    {
        var query = ApplyScope(_db.DuAns.AsNoTracking(), currentUser);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            query = query.Where(da =>
                da.MaDuAn.ToLower().Contains(keyword) ||
                da.TenDuAn.ToLower().Contains(keyword));
        }

        if (!string.IsNullOrWhiteSpace(maChuDauTu))
            query = query.Where(da => da.MaChuDauTu == maChuDauTu);

        if (nam.HasValue)
            query = query.Where(da => da.NgayBatDau.Year <= nam.Value && da.NgayKetThuc.Year >= nam.Value);

        if (trangThai.HasValue)
            query = query.Where(da => da.TrangThai == trangThai.Value);

        return await query
            .OrderByDescending(da => da.MaDuAn)
            .Select(da => new ProjectListItemDto(
                da.MaDuAn,
                da.TenDuAn,
                da.NgayBatDau,
                da.NgayKetThuc,
                da.DiaDiem,
                da.TrangThai,
                da.TongVonDuToan,
                da.MaChuDauTu,
                da.ChuDauTu.TenChuDauTu,
                da.MaPhong,
                da.PhongBan.TenPhong,
                da.HopDongs.Count,
                da.PhanBos.Count))
            .ToListAsync(cancellationToken);
    }

    public async Task<ProjectDetailDto> GetProjectByIdAsync(
        string id,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var duAn = await _db.DuAns
            .AsNoTracking()
            .Include(da => da.ChuDauTu)
            .Include(da => da.PhongBan)
            .Include(da => da.PhanBos)
                .ThenInclude(pb => pb.ThanhVien)
                    .ThenInclude(tv => tv.PhongBan)
            .Include(da => da.PhanBos)
                .ThenInclude(pb => pb.ThanhVien)
                    .ThenInclude(tv => tv.TaiKhoan)
            .FirstOrDefaultAsync(da => da.MaDuAn == id, cancellationToken)
            ?? throw new DomainValidationException("Project not found.", 404);

        EnsureInScope(duAn, currentUser);

        var soHopDong = await _db.HopDongs.CountAsync(hd => hd.MaDuAn == id, cancellationToken);
        var tongGiaTriHopDong = await _db.HopDongs
            .Where(hd => hd.MaDuAn == id)
            .SumAsync(hd => (decimal?)hd.GiaTriHopDong, cancellationToken) ?? 0m;
        var tongKeHoachVon = await _db.KeHoachVons
            .Where(kh => kh.MaDuAn == id && kh.TrangThai != TrangThaiKHV.TuChoi)
            .SumAsync(kh => (decimal?)kh.SoVonPhanBo, cancellationToken) ?? 0m;
        var tongDaGiaiNgan = await _db.GiaiNgans
            .Where(gn => gn.HopDong.MaDuAn == id && gn.TrangThai == TrangThaiGiaiNgan.ThanhCong)
            .SumAsync(gn => (decimal?)gn.SoTienGiaiNgan, cancellationToken) ?? 0m;

        var assignments = duAn.PhanBos
            .OrderBy(pb => pb.MaPhanBo)
            .Select(pb => new AssignmentDto(
                pb.MaPhanBo,
                pb.MaDuAn,
                pb.MaThanhVien,
                pb.ThanhVien.HoTen,
                pb.ThanhVien.MaPhongBan,
                pb.ThanhVien.PhongBan.TenPhong,
                pb.ThanhVien.TaiKhoan?.VaiTroHeThong,
                pb.VaiTro,
                pb.NgayBatDau))
            .ToList();

        return new ProjectDetailDto(
            duAn.MaDuAn,
            duAn.TenDuAn,
            duAn.NgayBatDau,
            duAn.NgayKetThuc,
            duAn.DiaDiem,
            duAn.TrangThai,
            duAn.TongVonDuToan,
            duAn.MaChuDauTu,
            duAn.ChuDauTu.TenChuDauTu,
            duAn.MaPhong,
            duAn.PhongBan.TenPhong,
            soHopDong,
            tongGiaTriHopDong,
            tongKeHoachVon,
            tongDaGiaiNgan,
            duAn.ChoPhepChinhSua() && currentUser.VaiTro == VaiTroHeThong.TruongPhong && duAn.MaPhong == currentUser.MaPhongBan,
            duAn.ChoPhepXoa() && currentUser.VaiTro == VaiTroHeThong.TruongPhong && duAn.MaPhong == currentUser.MaPhongBan,
            duAn.ChoPhepLapKeHoachVaKyHD(),
            duAn.ChoPhepThiCongVaNghiemThu(),
            duAn.ChoPhepGiaiNgan(),
            duAn.GetAllowedTransitions(currentUser.VaiTro),
            assignments);
    }

    public async Task<ProjectDetailDto> CreateProjectAsync(
        CreateProjectRequest request,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var ten = request.TenDuAn.Trim();
        if (string.IsNullOrWhiteSpace(ten))
            throw new DomainValidationException("Project name is required.", 400);

        if (request.NgayKetThuc < request.NgayBatDau)
            throw new DomainValidationException("End date must be on or after start date.", 400);

        if (request.TongVonDuToan <= 0)
            throw new DomainValidationException("Total estimated capital must be greater than 0.", 400);

        var investorExists = await _db.ChuDauTus.AnyAsync(x => x.MaChuDauTu == request.MaChuDauTu, cancellationToken);
        if (!investorExists)
            throw new DomainValidationException("Investor not found.", 404);

        var deptExists = await _db.PhongBans.AnyAsync(x => x.MaPhong == currentUser.MaPhongBan, cancellationToken);
        if (!deptExists)
            throw new DomainValidationException("User department not found.", 404);

        var year = DateTime.UtcNow.Year;
        var prefix = $"DA-{year}-";
        var lastCode = await _db.DuAns
            .Where(da => da.MaDuAn.StartsWith(prefix))
            .OrderByDescending(da => da.MaDuAn.Length)
            .ThenByDescending(da => da.MaDuAn)
            .Select(da => da.MaDuAn)
            .FirstOrDefaultAsync(cancellationToken);

        var duAn = new DuAn
        {
            MaDuAn = CodeGenerator.NextYearlyCode("DA", year, lastCode),
            TenDuAn = ten,
            NgayBatDau = request.NgayBatDau,
            NgayKetThuc = request.NgayKetThuc,
            DiaDiem = string.IsNullOrWhiteSpace(request.DiaDiem) ? null : request.DiaDiem.Trim(),
            TrangThai = TrangThaiDuAn.ChuanBi,
            TongVonDuToan = request.TongVonDuToan,
            MaChuDauTu = request.MaChuDauTu,
            MaPhong = currentUser.MaPhongBan
        };

        _db.DuAns.Add(duAn);
        await _db.SaveChangesAsync(cancellationToken);

        return await GetProjectByIdAsync(duAn.MaDuAn, currentUser, cancellationToken);
    }

    public async Task<ProjectDetailDto> UpdateProjectAsync(
        string id,
        UpdateProjectRequest request,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var duAn = await _db.DuAns
            .FirstOrDefaultAsync(da => da.MaDuAn == id, cancellationToken)
            ?? throw new DomainValidationException("Project not found.", 404);

        if (duAn.MaPhong != currentUser.MaPhongBan)
            throw new DomainValidationException("Access denied: project belongs to another department.", 403);

        if (!duAn.ChoPhepChinhSua())
            throw new DomainValidationException($"Project cannot be edited in status {duAn.TrangThai}.", 400);

        var ten = request.TenDuAn.Trim();
        if (string.IsNullOrWhiteSpace(ten))
            throw new DomainValidationException("Project name is required.", 400);

        if (request.NgayKetThuc < request.NgayBatDau)
            throw new DomainValidationException("End date must be on or after start date.", 400);

        if (request.TongVonDuToan <= 0)
            throw new DomainValidationException("Total estimated capital must be greater than 0.", 400);

        var investorExists = await _db.ChuDauTus.AnyAsync(x => x.MaChuDauTu == request.MaChuDauTu, cancellationToken);
        if (!investorExists)
            throw new DomainValidationException("Investor not found.", 404);

        // BR-04: Khong giam TongVonDuToan thap hon tong gia tri hop dong hoac tong KHV khong bi tu choi
        var totalContracts = await _db.HopDongs
            .Where(hd => hd.MaDuAn == id)
            .SumAsync(hd => (decimal?)hd.GiaTriHopDong, cancellationToken) ?? 0m;
        if (request.TongVonDuToan < totalContracts)
            throw new DomainValidationException(
                "Total estimated capital cannot be less than total signed contract value.",
                400);

        var totalCapitalPlans = await _db.KeHoachVons
            .Where(kh => kh.MaDuAn == id && kh.TrangThai != TrangThaiKHV.TuChoi)
            .SumAsync(kh => (decimal?)kh.SoVonPhanBo, cancellationToken) ?? 0m;
        if (request.TongVonDuToan < totalCapitalPlans)
            throw new DomainValidationException(
                "Total estimated capital cannot be less than total active capital plans.",
                400);

        duAn.TenDuAn = ten;
        duAn.NgayBatDau = request.NgayBatDau;
        duAn.NgayKetThuc = request.NgayKetThuc;
        duAn.DiaDiem = string.IsNullOrWhiteSpace(request.DiaDiem) ? null : request.DiaDiem.Trim();
        duAn.TongVonDuToan = request.TongVonDuToan;
        duAn.MaChuDauTu = request.MaChuDauTu;

        await _db.SaveChangesAsync(cancellationToken);

        return await GetProjectByIdAsync(id, currentUser, cancellationToken);
    }

    public async Task DeleteProjectAsync(
        string id,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        var duAn = await _db.DuAns
            .FirstOrDefaultAsync(da => da.MaDuAn == id, cancellationToken)
            ?? throw new DomainValidationException("Project not found.", 404);

        if (duAn.MaPhong != currentUser.MaPhongBan)
            throw new DomainValidationException("Access denied: project belongs to another department.", 403);

        if (!duAn.ChoPhepXoa())
            throw new DomainValidationException($"Project can only be deleted in status ChuanBi (current: {duAn.TrangThai}).", 400);

        var hasDependencies =
            await _db.PhanBos.AnyAsync(x => x.MaDuAn == id, cancellationToken) ||
            await _db.KeHoachVons.AnyAsync(x => x.MaDuAn == id, cancellationToken) ||
            await _db.HopDongs.AnyAsync(x => x.MaDuAn == id, cancellationToken);

        if (hasDependencies)
            throw new DomainValidationException("Cannot delete project that has related assignments, capital plans, or contracts.", 409);

        _db.DuAns.Remove(duAn);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<ProjectDetailDto> TransitionStatusAsync(
        string id,
        TrangThaiDuAn targetStatus,
        CurrentUserInfo currentUser,
        CancellationToken cancellationToken = default)
    {
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var duAn = await _db.DuAns
                .FirstOrDefaultAsync(da => da.MaDuAn == id, cancellationToken)
                ?? throw new DomainValidationException("Project not found.", 404);

            if (currentUser.VaiTro == VaiTroHeThong.TruongPhong && duAn.MaPhong != currentUser.MaPhongBan)
                throw new DomainValidationException("Access denied: project belongs to another department.", 403);

            var duDieuKien = true;
            if (duAn.TrangThai == TrangThaiDuAn.DangThucHien && targetStatus == TrangThaiDuAn.HoanThanh)
            {
                duDieuKien = await _completionValidator.CanCompleteProjectAsync(id, cancellationToken);
            }
            else if (duAn.TrangThai == TrangThaiDuAn.TamDung && targetStatus == TrangThaiDuAn.DongDuAn)
            {
                duDieuKien = !await _completionValidator.HasPendingDisbursementsAsync(id, cancellationToken);
            }

            duAn.ChuyenTrangThai(targetStatus, currentUser.VaiTro, duDieuKien);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitAsync(cancellationToken);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(cancellationToken);
            throw;
        }

        return await GetProjectByIdAsync(id, currentUser, cancellationToken);
    }

    private static IQueryable<DuAn> ApplyScope(IQueryable<DuAn> query, CurrentUserInfo user) =>
        user.VaiTro switch
        {
            VaiTroHeThong.LanhDao => query,
            VaiTroHeThong.TruongPhong => query.Where(da => da.MaPhong == user.MaPhongBan),
            VaiTroHeThong.CanBoDuAn or VaiTroHeThong.ThanhVien =>
                query.Where(da => da.PhanBos.Any(pb => pb.MaThanhVien == user.MaThanhVien)),
            _ => query.Where(_ => false)
        };

    private static void EnsureInScope(DuAn duAn, CurrentUserInfo user)
    {
        var allowed = user.VaiTro switch
        {
            VaiTroHeThong.LanhDao => true,
            VaiTroHeThong.TruongPhong => duAn.MaPhong == user.MaPhongBan,
            VaiTroHeThong.CanBoDuAn or VaiTroHeThong.ThanhVien =>
                duAn.PhanBos.Any(pb => pb.MaThanhVien == user.MaThanhVien),
            _ => false
        };

        if (!allowed)
            throw new DomainValidationException("Access denied for this project.", 403);
    }
}
