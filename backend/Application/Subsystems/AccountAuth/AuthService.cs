using Microsoft.EntityFrameworkCore;
using QldaApi.Application.Common;
using QldaApi.Domain.Entities;
using QldaApi.Domain.Enums;
using QldaApi.Domain.Exceptions;
using QldaApi.Infrastructure.Persistence;
using QldaApi.Infrastructure.Security;

namespace QldaApi.Application.Subsystems.AccountAuth;

public class AuthService : IAuthService
{
    private readonly QldaDbContext _db;
    private readonly IJwtTokenGenerator _jwtGenerator;

    public AuthService(QldaDbContext db, IJwtTokenGenerator jwtGenerator)
    {
        _db = db;
        _jwtGenerator = jwtGenerator;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedUsername = request.TenDangNhap.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedUsername) || string.IsNullOrWhiteSpace(request.MatKhau))
            throw new DomainValidationException("Username and password are required.", 400);

        var account = await _db.TaiKhoans
            .Include(t => t.ThanhVien)
                .ThenInclude(tv => tv.PhongBan)
            .FirstOrDefaultAsync(
                t => t.TenDangNhap.ToLower() == normalizedUsername,
                cancellationToken);

        if (account is null)
            throw new DomainValidationException("Invalid username or password.", 401);

        if (!account.TrangThai)
            throw new DomainValidationException("Account is locked by administrator.", 403);

        var utcNow = DateTime.UtcNow;
        if (account.DangBiKhoaTam(utcNow))
        {
            var remainingMinutes = Math.Max(1, (int)Math.Ceiling((account.KhoaDen!.Value - utcNow).TotalMinutes));
            throw new DomainValidationException(
                $"Account is temporarily locked due to failed login attempts. Try again in {remainingMinutes} minute(s).",
                423);
        }

        if (!BCrypt.Net.BCrypt.Verify(request.MatKhau, account.MatKhauHash))
        {
            account.GhiNhanDangNhapSai(utcNow);
            await _db.SaveChangesAsync(cancellationToken);

            if (account.DangBiKhoaTam(utcNow))
            {
                throw new DomainValidationException(
                    "Account is temporarily locked for 15 minutes after 5 consecutive failed login attempts.",
                    423);
            }

            throw new DomainValidationException("Invalid username or password.", 401);
        }

        if (account.SoLanSai > 0 || account.KhoaDen.HasValue)
        {
            account.ResetDangNhapSai();
            await _db.SaveChangesAsync(cancellationToken);
        }

        var token = _jwtGenerator.GenerateToken(account);
        return new LoginResponseDto(token, ToAuthUserDto(account));
    }

    public async Task<AuthUserDto> GetCurrentUserAsync(string maTaiKhoan, CancellationToken cancellationToken = default)
    {
        var account = await _db.TaiKhoans
            .AsNoTracking()
            .Include(t => t.ThanhVien)
                .ThenInclude(tv => tv.PhongBan)
            .FirstOrDefaultAsync(t => t.MaTaiKhoan == maTaiKhoan, cancellationToken);

        if (account is null || !account.TrangThai)
            throw new DomainValidationException("Account not found or locked.", 401);

        return ToAuthUserDto(account);
    }

    public async Task ChangePasswordAsync(
        string maTaiKhoan,
        ChangePasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.MatKhauMoi) || request.MatKhauMoi.Length < 6)
            throw new DomainValidationException("New password must be at least 6 characters.", 400);

        var account = await _db.TaiKhoans
            .FirstOrDefaultAsync(t => t.MaTaiKhoan == maTaiKhoan, cancellationToken);

        if (account is null)
            throw new DomainValidationException("Account not found.", 404);

        if (!BCrypt.Net.BCrypt.Verify(request.MatKhauCu, account.MatKhauHash))
            throw new DomainValidationException("Current password is incorrect.", 400);

        account.MatKhauHash = BCrypt.Net.BCrypt.HashPassword(request.MatKhauMoi);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AccountItemDto>> GetAccountsAsync(
        string? search,
        VaiTroHeThong? vaiTro,
        bool? trangThai,
        CancellationToken cancellationToken = default)
    {
        var query = _db.TaiKhoans
            .AsNoTracking()
            .Include(t => t.ThanhVien)
                .ThenInclude(tv => tv.PhongBan)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            query = query.Where(t =>
                t.MaTaiKhoan.ToLower().Contains(keyword) ||
                t.TenDangNhap.ToLower().Contains(keyword) ||
                t.ThanhVien.HoTen.ToLower().Contains(keyword) ||
                t.MaThanhVien.ToLower().Contains(keyword));
        }

        if (vaiTro.HasValue)
            query = query.Where(t => t.VaiTroHeThong == vaiTro.Value);

        if (trangThai.HasValue)
            query = query.Where(t => t.TrangThai == trangThai.Value);

        var utcNow = DateTime.UtcNow;
        var items = await query
            .OrderBy(t => t.MaTaiKhoan)
            .ToListAsync(cancellationToken);

        return items.Select(t => ToAccountItemDto(t, utcNow)).ToList();
    }

    public async Task<AccountItemDto> CreateAccountAsync(
        CreateAccountRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalizedUsername = request.TenDangNhap.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedUsername))
            throw new DomainValidationException("Username is required.", 400);

        var member = await _db.ThanhViens
            .Include(tv => tv.PhongBan)
            .FirstOrDefaultAsync(tv => tv.MaThanhVien == request.MaThanhVien, cancellationToken);

        if (member is null)
            throw new DomainValidationException("Member not found.", 404);

        var memberHasAccount = await _db.TaiKhoans
            .AnyAsync(t => t.MaThanhVien == request.MaThanhVien, cancellationToken);
        if (memberHasAccount)
            throw new DomainValidationException("This member already has an account.", 409);

        var usernameExists = await _db.TaiKhoans
            .AnyAsync(t => t.TenDangNhap.ToLower() == normalizedUsername, cancellationToken);
        if (usernameExists)
            throw new DomainValidationException("Username already exists.", 409);

        var lastCode = await _db.TaiKhoans
            .OrderByDescending(t => t.MaTaiKhoan.Length)
            .ThenByDescending(t => t.MaTaiKhoan)
            .Select(t => t.MaTaiKhoan)
            .FirstOrDefaultAsync(cancellationToken);

        var account = new TaiKhoan
        {
            MaTaiKhoan = CodeGenerator.NextCode("TK", lastCode),
            MaThanhVien = member.MaThanhVien,
            TenDangNhap = normalizedUsername,
            MatKhauHash = BCrypt.Net.BCrypt.HashPassword(request.MatKhau),
            VaiTroHeThong = request.VaiTroHeThong,
            TrangThai = true,
            SoLanSai = 0,
            KhoaDen = null,
            ThanhVien = member
        };

        _db.TaiKhoans.Add(account);
        await _db.SaveChangesAsync(cancellationToken);

        return ToAccountItemDto(account, DateTime.UtcNow);
    }

    public async Task<AccountItemDto> AssignRoleAsync(
        string maTaiKhoan,
        VaiTroHeThong vaiTro,
        string currentAccountId,
        CancellationToken cancellationToken = default)
    {
        var account = await _db.TaiKhoans
            .Include(t => t.ThanhVien)
                .ThenInclude(tv => tv.PhongBan)
            .FirstOrDefaultAsync(t => t.MaTaiKhoan == maTaiKhoan, cancellationToken);

        if (account is null)
            throw new DomainValidationException("Account not found.", 404);

        if (account.MaTaiKhoan == currentAccountId && vaiTro != VaiTroHeThong.Admin)
            throw new DomainValidationException("Cannot remove your own Admin role.", 400);

        account.VaiTroHeThong = vaiTro;
        await _db.SaveChangesAsync(cancellationToken);

        return ToAccountItemDto(account, DateTime.UtcNow);
    }

    public async Task<AccountItemDto> SetLockStatusAsync(
        string maTaiKhoan,
        bool locked,
        string currentAccountId,
        CancellationToken cancellationToken = default)
    {
        var account = await _db.TaiKhoans
            .Include(t => t.ThanhVien)
                .ThenInclude(tv => tv.PhongBan)
            .FirstOrDefaultAsync(t => t.MaTaiKhoan == maTaiKhoan, cancellationToken);

        if (account is null)
            throw new DomainValidationException("Account not found.", 404);

        if (locked && account.MaTaiKhoan == currentAccountId)
            throw new DomainValidationException("Cannot lock your own account.", 400);

        if (locked)
            account.KhoaTaiKhoan();
        else
            account.MoKhoa();

        await _db.SaveChangesAsync(cancellationToken);

        return ToAccountItemDto(account, DateTime.UtcNow);
    }

    public async Task ResetPasswordAsync(
        string maTaiKhoan,
        string matKhauMoi,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(matKhauMoi) || matKhauMoi.Length < 6)
            throw new DomainValidationException("New password must be at least 6 characters.", 400);

        var account = await _db.TaiKhoans
            .FirstOrDefaultAsync(t => t.MaTaiKhoan == maTaiKhoan, cancellationToken);

        if (account is null)
            throw new DomainValidationException("Account not found.", 404);

        account.MatKhauHash = BCrypt.Net.BCrypt.HashPassword(matKhauMoi);
        account.ResetDangNhapSai();
        await _db.SaveChangesAsync(cancellationToken);
    }

    private static AuthUserDto ToAuthUserDto(TaiKhoan account) => new(
        account.MaTaiKhoan,
        account.MaThanhVien,
        account.TenDangNhap,
        account.ThanhVien.HoTen,
        account.ThanhVien.MaPhongBan,
        account.ThanhVien.PhongBan.TenPhong,
        account.VaiTroHeThong);

    private static AccountItemDto ToAccountItemDto(TaiKhoan account, DateTime utcNow) => new(
        account.MaTaiKhoan,
        account.MaThanhVien,
        account.ThanhVien.HoTen,
        account.ThanhVien.MaPhongBan,
        account.ThanhVien.PhongBan.TenPhong,
        account.TenDangNhap,
        account.VaiTroHeThong,
        account.TrangThai,
        account.SoLanSai,
        account.KhoaDen,
        account.DangBiKhoaTam(utcNow));
}
