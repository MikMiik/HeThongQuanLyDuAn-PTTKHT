using System.ComponentModel.DataAnnotations;
using QldaApi.Application.Subsystems.HR;
using QldaApi.Domain.Enums;

namespace QldaApi.Application.Subsystems.Project;

public sealed record ProjectListItemDto(
    string MaDuAn,
    string TenDuAn,
    DateOnly NgayBatDau,
    DateOnly NgayKetThuc,
    string? DiaDiem,
    TrangThaiDuAn TrangThai,
    decimal TongVonDuToan,
    string MaChuDauTu,
    string TenChuDauTu,
    string MaPhong,
    string TenPhong,
    int SoHopDong,
    int SoPhanBo);

public sealed record ProjectDetailDto(
    string MaDuAn,
    string TenDuAn,
    DateOnly NgayBatDau,
    DateOnly NgayKetThuc,
    string? DiaDiem,
    TrangThaiDuAn TrangThai,
    decimal TongVonDuToan,
    string MaChuDauTu,
    string TenChuDauTu,
    string MaPhong,
    string TenPhong,
    int SoHopDong,
    decimal TongGiaTriHopDong,
    decimal TongKeHoachVon,
    decimal TongDaGiaiNgan,
    bool CanEdit,
    bool CanDelete,
    bool CanPlanCapitalAndSignContract,
    bool CanConstructAndAccept,
    bool CanDisburse,
    IReadOnlyList<TrangThaiDuAn> AllowedTransitions,
    IReadOnlyList<AssignmentDto> PhanBos);

public sealed record CreateProjectRequest(
    [Required, MaxLength(150)] string TenDuAn,
    [Required] DateOnly NgayBatDau,
    [Required] DateOnly NgayKetThuc,
    [MaxLength(255)] string? DiaDiem,
    [Range(0.01, double.MaxValue)] decimal TongVonDuToan,
    [Required] string MaChuDauTu);

public sealed record UpdateProjectRequest(
    [Required, MaxLength(150)] string TenDuAn,
    [Required] DateOnly NgayBatDau,
    [Required] DateOnly NgayKetThuc,
    [MaxLength(255)] string? DiaDiem,
    [Range(0.01, double.MaxValue)] decimal TongVonDuToan,
    [Required] string MaChuDauTu);

public sealed record TransitionProjectRequest(
    [Required] TrangThaiDuAn TrangThaiDich);
