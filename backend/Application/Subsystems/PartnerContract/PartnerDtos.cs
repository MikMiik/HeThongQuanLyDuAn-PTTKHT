using System.ComponentModel.DataAnnotations;

namespace QldaApi.Application.Subsystems.PartnerContract;

public sealed record InvestorDto(
    string MaChuDauTu,
    string TenChuDauTu,
    string MaSoThue,
    string? DiaChi,
    string? SoDienThoai,
    string? Email,
    string? NguoiDaiDien,
    int SoDuAn);

public sealed record InvestorRequest(
    [Required, MaxLength(100)] string TenChuDauTu,
    [Required, MaxLength(20)] string MaSoThue,
    [MaxLength(255)] string? DiaChi,
    [MaxLength(15)] string? SoDienThoai,
    [MaxLength(50)] string? Email,
    [MaxLength(50)] string? NguoiDaiDien);

public sealed record ContractorDto(
    string MaNhaThau,
    string TenNhaThau,
    string MaSoThue,
    string? DiaChi,
    string? SoDienThoai,
    string? Email,
    string? NguoiDaiDien,
    string? LinhVuc,
    int SoHopDong);

public sealed record ContractorRequest(
    [Required, MaxLength(100)] string TenNhaThau,
    [Required, MaxLength(20)] string MaSoThue,
    [MaxLength(255)] string? DiaChi,
    [MaxLength(15)] string? SoDienThoai,
    [MaxLength(50)] string? Email,
    [MaxLength(50)] string? NguoiDaiDien,
    [MaxLength(100)] string? LinhVuc);
