using Microsoft.EntityFrameworkCore;
using QldaApi.Application.Common;
using QldaApi.Domain.Entities;
using QldaApi.Domain.Exceptions;
using QldaApi.Infrastructure.Persistence;

namespace QldaApi.Application.Subsystems.PartnerContract;

public class PartnerService : IPartnerService
{
    private readonly QldaDbContext _db;

    public PartnerService(QldaDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<InvestorDto>> GetInvestorsAsync(
        string? search,
        CancellationToken cancellationToken = default)
    {
        var query = _db.ChuDauTus.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            query = query.Where(x =>
                x.MaChuDauTu.ToLower().Contains(keyword) ||
                x.TenChuDauTu.ToLower().Contains(keyword) ||
                x.MaSoThue.ToLower().Contains(keyword));
        }

        return await query
            .OrderBy(x => x.MaChuDauTu)
            .Select(x => new InvestorDto(
                x.MaChuDauTu,
                x.TenChuDauTu,
                x.MaSoThue,
                x.DiaChi,
                x.SoDienThoai,
                x.Email,
                x.NguoiDaiDien,
                x.DuAns.Count))
            .ToListAsync(cancellationToken);
    }

    public async Task<InvestorDto> CreateInvestorAsync(
        InvestorRequest request,
        CancellationToken cancellationToken = default)
    {
        var ten = request.TenChuDauTu.Trim();
        var mst = request.MaSoThue.Trim();
        if (string.IsNullOrWhiteSpace(ten) || string.IsNullOrWhiteSpace(mst))
            throw new DomainValidationException("Investor name and tax code are required.", 400);

        var mstExists = await _db.ChuDauTus.AnyAsync(x => x.MaSoThue == mst, cancellationToken);
        if (mstExists)
            throw new DomainValidationException("Tax code already exists for another investor.", 409);

        var lastCode = await _db.ChuDauTus
            .OrderByDescending(x => x.MaChuDauTu.Length)
            .ThenByDescending(x => x.MaChuDauTu)
            .Select(x => x.MaChuDauTu)
            .FirstOrDefaultAsync(cancellationToken);

        var entity = new ChuDauTu
        {
            MaChuDauTu = CodeGenerator.NextCode("CDT", lastCode),
            TenChuDauTu = ten,
            MaSoThue = mst,
            DiaChi = NormalizeOptional(request.DiaChi),
            SoDienThoai = NormalizeOptional(request.SoDienThoai),
            Email = NormalizeOptional(request.Email),
            NguoiDaiDien = NormalizeOptional(request.NguoiDaiDien)
        };

        _db.ChuDauTus.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        return new InvestorDto(
            entity.MaChuDauTu,
            entity.TenChuDauTu,
            entity.MaSoThue,
            entity.DiaChi,
            entity.SoDienThoai,
            entity.Email,
            entity.NguoiDaiDien,
            0);
    }

    public async Task<InvestorDto> UpdateInvestorAsync(
        string id,
        InvestorRequest request,
        CancellationToken cancellationToken = default)
    {
        var entity = await _db.ChuDauTus
            .Include(x => x.DuAns)
            .FirstOrDefaultAsync(x => x.MaChuDauTu == id, cancellationToken)
            ?? throw new DomainValidationException("Investor not found.", 404);

        var ten = request.TenChuDauTu.Trim();
        var mst = request.MaSoThue.Trim();
        if (string.IsNullOrWhiteSpace(ten) || string.IsNullOrWhiteSpace(mst))
            throw new DomainValidationException("Investor name and tax code are required.", 400);

        var mstExists = await _db.ChuDauTus.AnyAsync(
            x => x.MaChuDauTu != id && x.MaSoThue == mst,
            cancellationToken);
        if (mstExists)
            throw new DomainValidationException("Tax code already exists for another investor.", 409);

        entity.TenChuDauTu = ten;
        entity.MaSoThue = mst;
        entity.DiaChi = NormalizeOptional(request.DiaChi);
        entity.SoDienThoai = NormalizeOptional(request.SoDienThoai);
        entity.Email = NormalizeOptional(request.Email);
        entity.NguoiDaiDien = NormalizeOptional(request.NguoiDaiDien);

        await _db.SaveChangesAsync(cancellationToken);

        return new InvestorDto(
            entity.MaChuDauTu,
            entity.TenChuDauTu,
            entity.MaSoThue,
            entity.DiaChi,
            entity.SoDienThoai,
            entity.Email,
            entity.NguoiDaiDien,
            entity.DuAns.Count);
    }

    public async Task DeleteInvestorAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.ChuDauTus
            .FirstOrDefaultAsync(x => x.MaChuDauTu == id, cancellationToken)
            ?? throw new DomainValidationException("Investor not found.", 404);

        var hasProjects = await _db.DuAns.AnyAsync(da => da.MaChuDauTu == id, cancellationToken);
        if (hasProjects)
            throw new DomainValidationException("Cannot delete investor linked to existing projects.", 409);

        _db.ChuDauTus.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ContractorDto>> GetContractorsAsync(
        string? search,
        CancellationToken cancellationToken = default)
    {
        var query = _db.NhaThaus.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            query = query.Where(x =>
                x.MaNhaThau.ToLower().Contains(keyword) ||
                x.TenNhaThau.ToLower().Contains(keyword) ||
                x.MaSoThue.ToLower().Contains(keyword) ||
                (x.LinhVuc != null && x.LinhVuc.ToLower().Contains(keyword)));
        }

        return await query
            .OrderBy(x => x.MaNhaThau)
            .Select(x => new ContractorDto(
                x.MaNhaThau,
                x.TenNhaThau,
                x.MaSoThue,
                x.DiaChi,
                x.SoDienThoai,
                x.Email,
                x.NguoiDaiDien,
                x.LinhVuc,
                x.HopDongs.Count))
            .ToListAsync(cancellationToken);
    }

    public async Task<ContractorDto> CreateContractorAsync(
        ContractorRequest request,
        CancellationToken cancellationToken = default)
    {
        var ten = request.TenNhaThau.Trim();
        var mst = request.MaSoThue.Trim();
        if (string.IsNullOrWhiteSpace(ten) || string.IsNullOrWhiteSpace(mst))
            throw new DomainValidationException("Contractor name and tax code are required.", 400);

        var mstExists = await _db.NhaThaus.AnyAsync(x => x.MaSoThue == mst, cancellationToken);
        if (mstExists)
            throw new DomainValidationException("Tax code already exists for another contractor.", 409);

        var lastCode = await _db.NhaThaus
            .OrderByDescending(x => x.MaNhaThau.Length)
            .ThenByDescending(x => x.MaNhaThau)
            .Select(x => x.MaNhaThau)
            .FirstOrDefaultAsync(cancellationToken);

        var entity = new NhaThau
        {
            MaNhaThau = CodeGenerator.NextCode("NT", lastCode),
            TenNhaThau = ten,
            MaSoThue = mst,
            DiaChi = NormalizeOptional(request.DiaChi),
            SoDienThoai = NormalizeOptional(request.SoDienThoai),
            Email = NormalizeOptional(request.Email),
            NguoiDaiDien = NormalizeOptional(request.NguoiDaiDien),
            LinhVuc = NormalizeOptional(request.LinhVuc)
        };

        _db.NhaThaus.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        return new ContractorDto(
            entity.MaNhaThau,
            entity.TenNhaThau,
            entity.MaSoThue,
            entity.DiaChi,
            entity.SoDienThoai,
            entity.Email,
            entity.NguoiDaiDien,
            entity.LinhVuc,
            0);
    }

    public async Task<ContractorDto> UpdateContractorAsync(
        string id,
        ContractorRequest request,
        CancellationToken cancellationToken = default)
    {
        var entity = await _db.NhaThaus
            .Include(x => x.HopDongs)
            .FirstOrDefaultAsync(x => x.MaNhaThau == id, cancellationToken)
            ?? throw new DomainValidationException("Contractor not found.", 404);

        var ten = request.TenNhaThau.Trim();
        var mst = request.MaSoThue.Trim();
        if (string.IsNullOrWhiteSpace(ten) || string.IsNullOrWhiteSpace(mst))
            throw new DomainValidationException("Contractor name and tax code are required.", 400);

        var mstExists = await _db.NhaThaus.AnyAsync(
            x => x.MaNhaThau != id && x.MaSoThue == mst,
            cancellationToken);
        if (mstExists)
            throw new DomainValidationException("Tax code already exists for another contractor.", 409);

        entity.TenNhaThau = ten;
        entity.MaSoThue = mst;
        entity.DiaChi = NormalizeOptional(request.DiaChi);
        entity.SoDienThoai = NormalizeOptional(request.SoDienThoai);
        entity.Email = NormalizeOptional(request.Email);
        entity.NguoiDaiDien = NormalizeOptional(request.NguoiDaiDien);
        entity.LinhVuc = NormalizeOptional(request.LinhVuc);

        await _db.SaveChangesAsync(cancellationToken);

        return new ContractorDto(
            entity.MaNhaThau,
            entity.TenNhaThau,
            entity.MaSoThue,
            entity.DiaChi,
            entity.SoDienThoai,
            entity.Email,
            entity.NguoiDaiDien,
            entity.LinhVuc,
            entity.HopDongs.Count);
    }

    public async Task DeleteContractorAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.NhaThaus
            .FirstOrDefaultAsync(x => x.MaNhaThau == id, cancellationToken)
            ?? throw new DomainValidationException("Contractor not found.", 404);

        var hasContracts = await _db.HopDongs.AnyAsync(hd => hd.MaNhaThau == id, cancellationToken);
        if (hasContracts)
            throw new DomainValidationException("Cannot delete contractor linked to existing contracts.", 409);

        _db.NhaThaus.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
