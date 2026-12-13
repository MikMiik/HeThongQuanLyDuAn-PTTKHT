using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using QldaApi.Domain.Entities;

namespace QldaApi.Infrastructure.Security;

public interface IJwtTokenGenerator
{
    string GenerateToken(TaiKhoan account);
}

public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly IConfiguration _configuration;

    public JwtTokenGenerator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(TaiKhoan account)
    {
        var secret = _configuration["Jwt:Secret"]
            ?? "QldaDauTuCong_SuperSecretKey_Min32Chars_2026!";
        var issuer = _configuration["Jwt:Issuer"] ?? "QldaApi";
        var audience = _configuration["Jwt:Audience"] ?? "QldaWeb";
        var expiresMinutes = int.TryParse(_configuration["Jwt:ExpiresMinutes"], out var mins) && mins > 0
            ? mins
            : 30;

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, account.MaTaiKhoan),
            new(ClaimTypes.NameIdentifier, account.MaTaiKhoan),
            new("maThanhVien", account.MaThanhVien),
            new("maPhongBan", account.ThanhVien?.MaPhongBan ?? string.Empty),
            new("hoTen", account.ThanhVien?.HoTen ?? account.TenDangNhap),
            new(ClaimTypes.Name, account.TenDangNhap),
            new(ClaimTypes.Role, account.VaiTroHeThong.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
