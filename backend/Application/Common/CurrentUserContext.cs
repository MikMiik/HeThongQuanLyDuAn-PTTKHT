using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using QldaApi.Domain.Enums;
using QldaApi.Domain.Exceptions;

namespace QldaApi.Application.Common;

public sealed record CurrentUserInfo(
    string MaTaiKhoan,
    string MaThanhVien,
    string MaPhongBan,
    string HoTen,
    VaiTroHeThong VaiTro);

public static class CurrentUserContext
{
    public static CurrentUserInfo FromPrincipal(ClaimsPrincipal principal)
    {
        var maTaiKhoan = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var maThanhVien = principal.FindFirstValue("maThanhVien");
        var maPhongBan = principal.FindFirstValue("maPhongBan") ?? string.Empty;
        var hoTen = principal.FindFirstValue("hoTen") ?? string.Empty;
        var roleStr = principal.FindFirstValue(ClaimTypes.Role);

        if (string.IsNullOrWhiteSpace(maTaiKhoan)
            || string.IsNullOrWhiteSpace(maThanhVien)
            || !Enum.TryParse<VaiTroHeThong>(roleStr, out var vaiTro))
        {
            throw new DomainValidationException("Invalid authentication context.", 401);
        }

        return new CurrentUserInfo(maTaiKhoan, maThanhVien, maPhongBan, hoTen, vaiTro);
    }
}
