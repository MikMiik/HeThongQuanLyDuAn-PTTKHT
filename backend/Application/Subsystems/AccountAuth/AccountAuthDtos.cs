using System.ComponentModel.DataAnnotations;
using QldaApi.Domain.Enums;

namespace QldaApi.Application.Subsystems.AccountAuth;

public sealed record LoginRequest(
    [Required] string TenDangNhap,
    [Required] string MatKhau);

public sealed record AuthUserDto(
    string MaTaiKhoan,
    string MaThanhVien,
    string TenDangNhap,
    string HoTen,
    string MaPhongBan,
    string TenPhongBan,
    VaiTroHeThong VaiTroHeThong);

public sealed record LoginResponseDto(
    string Token,
    AuthUserDto User);

public sealed record ChangePasswordRequest(
    [Required] string MatKhauCu,
    [Required, MinLength(6)] string MatKhauMoi);

public sealed record AccountItemDto(
    string MaTaiKhoan,
    string MaThanhVien,
    string HoTen,
    string MaPhongBan,
    string TenPhongBan,
    string TenDangNhap,
    VaiTroHeThong VaiTroHeThong,
    bool TrangThai,
    int SoLanSai,
    DateTime? KhoaDen,
    bool DangBiKhoaTam);

public sealed record CreateAccountRequest(
    [Required] string MaThanhVien,
    [Required, MinLength(3), MaxLength(50)] string TenDangNhap,
    [Required, MinLength(6), MaxLength(100)] string MatKhau,
    [Required] VaiTroHeThong VaiTroHeThong);

public sealed record UpdateAccountRoleRequest(
    [Required] VaiTroHeThong VaiTroHeThong);

public sealed record SetAccountLockRequest(
    bool Locked);

public sealed record ResetPasswordRequest(
    [Required, MinLength(6), MaxLength(100)] string MatKhauMoi);
