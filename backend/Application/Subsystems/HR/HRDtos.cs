using System.ComponentModel.DataAnnotations;
using QldaApi.Domain.Enums;

namespace QldaApi.Application.Subsystems.HR;

public sealed record DepartmentDto(
    string MaPhong,
    string TenPhong,
    string? TruongPhong,
    string? TenTruongPhong,
    int SoThanhVien,
    int SoDuAn);

public sealed record CreateDepartmentRequest(
    [Required, MaxLength(100)] string TenPhong,
    string? TruongPhong);

public sealed record UpdateDepartmentRequest(
    [Required, MaxLength(100)] string TenPhong,
    string? TruongPhong);

public sealed record MemberDto(
    string MaThanhVien,
    string MaPhongBan,
    string TenPhongBan,
    string HoTen,
    string? SoDienThoai,
    bool DaCoTaiKhoan,
    VaiTroHeThong? VaiTroHeThong,
    bool LaTruongPhong);

public sealed record CreateMemberRequest(
    [Required] string MaPhongBan,
    [Required, MaxLength(100)] string HoTen,
    [MaxLength(15)] string? SoDienThoai);

public sealed record UpdateMemberRequest(
    [Required] string MaPhongBan,
    [Required, MaxLength(100)] string HoTen,
    [MaxLength(15)] string? SoDienThoai);

public sealed record AssignmentDto(
    string MaPhanBo,
    string MaDuAn,
    string MaThanhVien,
    string HoTen,
    string MaPhongBan,
    string TenPhongBan,
    VaiTroHeThong? VaiTroHeThong,
    string VaiTro,
    DateOnly NgayBatDau);

public sealed record CreateAssignmentRequest(
    [Required] string MaDuAn,
    [Required] string MaThanhVien,
    [Required, MaxLength(50)] string VaiTro,
    DateOnly? NgayBatDau);
