using Microsoft.EntityFrameworkCore;
using QldaApi.Application.Common;
using QldaApi.Domain.Entities;
using QldaApi.Domain.Exceptions;
using QldaApi.Infrastructure.Persistence;

namespace QldaApi.Application.Subsystems.HR;

public class HRService : IHRService
{
    private readonly QldaDbContext _db;

    public HRService(QldaDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<DepartmentDto>> GetDepartmentsAsync(
        string? search,
        CancellationToken cancellationToken = default)
    {
        var query = _db.PhongBans
            .AsNoTracking()
            .Include(p => p.TruongPhongNav)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            query = query.Where(p =>
                p.MaPhong.ToLower().Contains(keyword) ||
                p.TenPhong.ToLower().Contains(keyword));
        }

        return await query
            .OrderBy(p => p.MaPhong)
            .Select(p => new DepartmentDto(
                p.MaPhong,
                p.TenPhong,
                p.TruongPhong,
                p.TruongPhongNav != null ? p.TruongPhongNav.HoTen : null,
                p.ThanhViens.Count,
                p.DuAns.Count))
            .ToListAsync(cancellationToken);
    }

    public async Task<DepartmentDto> CreateDepartmentAsync(
        CreateDepartmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var tenPhong = request.TenPhong.Trim();
        if (string.IsNullOrWhiteSpace(tenPhong))
            throw new DomainValidationException("Department name is required.", 400);

        var nameExists = await _db.PhongBans
            .AnyAsync(p => p.TenPhong.ToLower() == tenPhong.ToLower(), cancellationToken);
        if (nameExists)
            throw new DomainValidationException("Department name already exists.", 409);

        var truongPhongId = string.IsNullOrWhiteSpace(request.TruongPhong)
            ? null
            : request.TruongPhong.Trim();

        ThanhVien? manager = null;
        if (truongPhongId is not null)
        {
            manager = await _db.ThanhViens
                .FirstOrDefaultAsync(tv => tv.MaThanhVien == truongPhongId, cancellationToken)
                ?? throw new DomainValidationException("Selected department head not found.", 404);

            var alreadyHead = await _db.PhongBans
                .AnyAsync(p => p.TruongPhong == truongPhongId, cancellationToken);
            if (alreadyHead)
                throw new DomainValidationException("This member is already head of another department.", 409);
        }

        var lastCode = await _db.PhongBans
            .OrderByDescending(p => p.MaPhong.Length)
            .ThenByDescending(p => p.MaPhong)
            .Select(p => p.MaPhong)
            .FirstOrDefaultAsync(cancellationToken);

        var department = new PhongBan
        {
            MaPhong = CodeGenerator.NextCode("PB", lastCode),
            TenPhong = tenPhong,
            TruongPhong = truongPhongId
        };

        _db.PhongBans.Add(department);
        await _db.SaveChangesAsync(cancellationToken);

        return new DepartmentDto(
            department.MaPhong,
            department.TenPhong,
            department.TruongPhong,
            manager?.HoTen,
            0,
            0);
    }

    public async Task<DepartmentDto> UpdateDepartmentAsync(
        string maPhong,
        UpdateDepartmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var department = await _db.PhongBans
            .Include(p => p.ThanhViens)
            .Include(p => p.DuAns)
            .FirstOrDefaultAsync(p => p.MaPhong == maPhong, cancellationToken)
            ?? throw new DomainValidationException("Department not found.", 404);

        var tenPhong = request.TenPhong.Trim();
        if (string.IsNullOrWhiteSpace(tenPhong))
            throw new DomainValidationException("Department name is required.", 400);

        var nameExists = await _db.PhongBans
            .AnyAsync(p => p.MaPhong != maPhong && p.TenPhong.ToLower() == tenPhong.ToLower(), cancellationToken);
        if (nameExists)
            throw new DomainValidationException("Department name already exists.", 409);

        var truongPhongId = string.IsNullOrWhiteSpace(request.TruongPhong)
            ? null
            : request.TruongPhong.Trim();

        ThanhVien? manager = null;
        if (truongPhongId is not null)
        {
            manager = await _db.ThanhViens
                .FirstOrDefaultAsync(tv => tv.MaThanhVien == truongPhongId, cancellationToken)
                ?? throw new DomainValidationException("Selected department head not found.", 404);

            var alreadyHead = await _db.PhongBans
                .AnyAsync(p => p.MaPhong != maPhong && p.TruongPhong == truongPhongId, cancellationToken);
            if (alreadyHead)
                throw new DomainValidationException("This member is already head of another department.", 409);
        }

        department.TenPhong = tenPhong;
        department.TruongPhong = truongPhongId;
        await _db.SaveChangesAsync(cancellationToken);

        return new DepartmentDto(
            department.MaPhong,
            department.TenPhong,
            department.TruongPhong,
            manager?.HoTen,
            department.ThanhViens.Count,
            department.DuAns.Count);
    }

    public async Task DeleteDepartmentAsync(string maPhong, CancellationToken cancellationToken = default)
    {
        var department = await _db.PhongBans
            .FirstOrDefaultAsync(p => p.MaPhong == maPhong, cancellationToken)
            ?? throw new DomainValidationException("Department not found.", 404);

        var hasMembers = await _db.ThanhViens.AnyAsync(tv => tv.MaPhongBan == maPhong, cancellationToken);
        if (hasMembers)
            throw new DomainValidationException("Cannot delete department that still has members.", 409);

        var hasProjects = await _db.DuAns.AnyAsync(da => da.MaPhong == maPhong, cancellationToken);
        if (hasProjects)
            throw new DomainValidationException("Cannot delete department that is linked to projects.", 409);

        _db.PhongBans.Remove(department);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MemberDto>> GetMembersAsync(
        string? search,
        string? maPhongBan,
        bool? chuaCoTaiKhoan,
        CancellationToken cancellationToken = default)
    {
        var query = _db.ThanhViens
            .AsNoTracking()
            .Include(tv => tv.PhongBan)
            .Include(tv => tv.TaiKhoan)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            query = query.Where(tv =>
                tv.MaThanhVien.ToLower().Contains(keyword) ||
                tv.HoTen.ToLower().Contains(keyword) ||
                (tv.SoDienThoai != null && tv.SoDienThoai.ToLower().Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(maPhongBan))
            query = query.Where(tv => tv.MaPhongBan == maPhongBan);

        if (chuaCoTaiKhoan == true)
            query = query.Where(tv => tv.TaiKhoan == null);
        else if (chuaCoTaiKhoan == false)
            query = query.Where(tv => tv.TaiKhoan != null);

        var headIds = (await _db.PhongBans
            .AsNoTracking()
            .Where(p => p.TruongPhong != null)
            .Select(p => p.TruongPhong!)
            .ToListAsync(cancellationToken))
            .ToHashSet();

        var items = await query
            .OrderBy(tv => tv.MaThanhVien)
            .ToListAsync(cancellationToken);

        return items.Select(tv => new MemberDto(
            tv.MaThanhVien,
            tv.MaPhongBan,
            tv.PhongBan.TenPhong,
            tv.HoTen,
            tv.SoDienThoai,
            tv.TaiKhoan is not null,
            tv.TaiKhoan?.VaiTroHeThong,
            headIds.Contains(tv.MaThanhVien))).ToList();
    }

    public async Task<MemberDto> CreateMemberAsync(
        CreateMemberRequest request,
        CancellationToken cancellationToken = default)
    {
        var hoTen = request.HoTen.Trim();
        if (string.IsNullOrWhiteSpace(hoTen))
            throw new DomainValidationException("Member full name is required.", 400);

        var department = await _db.PhongBans
            .FirstOrDefaultAsync(p => p.MaPhong == request.MaPhongBan, cancellationToken)
            ?? throw new DomainValidationException("Department not found.", 404);

        var phone = string.IsNullOrWhiteSpace(request.SoDienThoai) ? null : request.SoDienThoai.Trim();
        if (phone is not null)
        {
            var phoneExists = await _db.ThanhViens
                .AnyAsync(tv => tv.SoDienThoai == phone, cancellationToken);
            if (phoneExists)
                throw new DomainValidationException("Phone number already exists.", 409);
        }

        var lastCode = await _db.ThanhViens
            .OrderByDescending(tv => tv.MaThanhVien.Length)
            .ThenByDescending(tv => tv.MaThanhVien)
            .Select(tv => tv.MaThanhVien)
            .FirstOrDefaultAsync(cancellationToken);

        var member = new ThanhVien
        {
            MaThanhVien = CodeGenerator.NextCode("TV", lastCode),
            MaPhongBan = department.MaPhong,
            HoTen = hoTen,
            SoDienThoai = phone
        };

        _db.ThanhViens.Add(member);
        await _db.SaveChangesAsync(cancellationToken);

        return new MemberDto(
            member.MaThanhVien,
            department.MaPhong,
            department.TenPhong,
            member.HoTen,
            member.SoDienThoai,
            false,
            null,
            false);
    }

    public async Task<MemberDto> UpdateMemberAsync(
        string maThanhVien,
        UpdateMemberRequest request,
        CancellationToken cancellationToken = default)
    {
        var member = await _db.ThanhViens
            .Include(tv => tv.TaiKhoan)
            .FirstOrDefaultAsync(tv => tv.MaThanhVien == maThanhVien, cancellationToken)
            ?? throw new DomainValidationException("Member not found.", 404);

        var hoTen = request.HoTen.Trim();
        if (string.IsNullOrWhiteSpace(hoTen))
            throw new DomainValidationException("Member full name is required.", 400);

        var department = await _db.PhongBans
            .FirstOrDefaultAsync(p => p.MaPhong == request.MaPhongBan, cancellationToken)
            ?? throw new DomainValidationException("Department not found.", 404);

        var phone = string.IsNullOrWhiteSpace(request.SoDienThoai) ? null : request.SoDienThoai.Trim();
        if (phone is not null)
        {
            var phoneExists = await _db.ThanhViens
                .AnyAsync(tv => tv.MaThanhVien != maThanhVien && tv.SoDienThoai == phone, cancellationToken);
            if (phoneExists)
                throw new DomainValidationException("Phone number already exists.", 409);
        }

        member.MaPhongBan = department.MaPhong;
        member.HoTen = hoTen;
        member.SoDienThoai = phone;
        await _db.SaveChangesAsync(cancellationToken);

        var isHead = await _db.PhongBans.AnyAsync(p => p.TruongPhong == maThanhVien, cancellationToken);

        return new MemberDto(
            member.MaThanhVien,
            department.MaPhong,
            department.TenPhong,
            member.HoTen,
            member.SoDienThoai,
            member.TaiKhoan is not null,
            member.TaiKhoan?.VaiTroHeThong,
            isHead);
    }

    public async Task DeleteMemberAsync(string maThanhVien, CancellationToken cancellationToken = default)
    {
        var member = await _db.ThanhViens
            .FirstOrDefaultAsync(tv => tv.MaThanhVien == maThanhVien, cancellationToken)
            ?? throw new DomainValidationException("Member not found.", 404);

        var isHead = await _db.PhongBans.AnyAsync(p => p.TruongPhong == maThanhVien, cancellationToken);
        if (isHead)
            throw new DomainValidationException("Cannot delete member who is currently a department head.", 409);

        var hasAccount = await _db.TaiKhoans.AnyAsync(tk => tk.MaThanhVien == maThanhVien, cancellationToken);
        if (hasAccount)
            throw new DomainValidationException("Cannot delete member who already has a system account.", 409);

        var hasAssignments = await _db.PhanBos.AnyAsync(pb => pb.MaThanhVien == maThanhVien, cancellationToken);
        if (hasAssignments)
            throw new DomainValidationException("Cannot delete member who is assigned to projects.", 409);

        _db.ThanhViens.Remove(member);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AssignmentDto>> GetProjectAssignmentsAsync(
        string maDuAn,
        CancellationToken cancellationToken = default)
    {
        var projectExists = await _db.DuAns.AnyAsync(da => da.MaDuAn == maDuAn, cancellationToken);
        if (!projectExists)
            throw new DomainValidationException("Project not found.", 404);

        return await _db.PhanBos
            .AsNoTracking()
            .Where(pb => pb.MaDuAn == maDuAn)
            .Include(pb => pb.ThanhVien)
                .ThenInclude(tv => tv.PhongBan)
            .Include(pb => pb.ThanhVien)
                .ThenInclude(tv => tv.TaiKhoan)
            .OrderBy(pb => pb.MaPhanBo)
            .Select(pb => new AssignmentDto(
                pb.MaPhanBo,
                pb.MaDuAn,
                pb.MaThanhVien,
                pb.ThanhVien.HoTen,
                pb.ThanhVien.MaPhongBan,
                pb.ThanhVien.PhongBan.TenPhong,
                pb.ThanhVien.TaiKhoan != null ? pb.ThanhVien.TaiKhoan.VaiTroHeThong : null,
                pb.VaiTro,
                pb.NgayBatDau))
            .ToListAsync(cancellationToken);
    }

    public async Task<AssignmentDto> CreateAssignmentAsync(
        CreateAssignmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var vaiTro = request.VaiTro.Trim();
        if (string.IsNullOrWhiteSpace(vaiTro))
            throw new DomainValidationException("Assignment role is required.", 400);

        var projectExists = await _db.DuAns.AnyAsync(da => da.MaDuAn == request.MaDuAn, cancellationToken);
        if (!projectExists)
            throw new DomainValidationException("Project not found.", 404);

        var member = await _db.ThanhViens
            .Include(tv => tv.PhongBan)
            .Include(tv => tv.TaiKhoan)
            .FirstOrDefaultAsync(tv => tv.MaThanhVien == request.MaThanhVien, cancellationToken)
            ?? throw new DomainValidationException("Member not found.", 404);

        var duplicate = await _db.PhanBos.AnyAsync(
            pb => pb.MaDuAn == request.MaDuAn
                && pb.MaThanhVien == request.MaThanhVien
                && pb.VaiTro.ToLower() == vaiTro.ToLower(),
            cancellationToken);
        if (duplicate)
            throw new DomainValidationException("Member is already assigned to this project with the same role.", 409);

        var lastCode = await _db.PhanBos
            .OrderByDescending(pb => pb.MaPhanBo.Length)
            .ThenByDescending(pb => pb.MaPhanBo)
            .Select(pb => pb.MaPhanBo)
            .FirstOrDefaultAsync(cancellationToken);

        var assignment = new PhanBo
        {
            MaPhanBo = CodeGenerator.NextCode("PBDA", lastCode),
            MaDuAn = request.MaDuAn,
            MaThanhVien = member.MaThanhVien,
            VaiTro = vaiTro,
            NgayBatDau = request.NgayBatDau ?? DateOnly.FromDateTime(DateTime.UtcNow)
        };

        _db.PhanBos.Add(assignment);
        await _db.SaveChangesAsync(cancellationToken);

        return new AssignmentDto(
            assignment.MaPhanBo,
            assignment.MaDuAn,
            assignment.MaThanhVien,
            member.HoTen,
            member.MaPhongBan,
            member.PhongBan.TenPhong,
            member.TaiKhoan?.VaiTroHeThong,
            assignment.VaiTro,
            assignment.NgayBatDau);
    }

    public async Task DeleteAssignmentAsync(string maPhanBo, CancellationToken cancellationToken = default)
    {
        var assignment = await _db.PhanBos
            .FirstOrDefaultAsync(pb => pb.MaPhanBo == maPhanBo, cancellationToken)
            ?? throw new DomainValidationException("Assignment not found.", 404);

        _db.PhanBos.Remove(assignment);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
