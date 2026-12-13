using System.ComponentModel.DataAnnotations;
using QldaApi.Domain.Enums;

namespace QldaApi.Application.Subsystems.Finance;

public sealed record CapitalPlanDto(
    string MaKeHoachVon,
    string MaDuAn,
    string TenDuAn,
    int Nam,
    decimal SoVonPhanBo,
    TrangThaiKHV TrangThai,
    decimal DaGiaiNgan,
    decimal HanMucConLai);

public sealed record CreateCapitalPlanRequest(
    [Required] string MaDuAn,
    [Range(2000, 2100)] int Nam,
    [Range(0.01, double.MaxValue)] decimal SoVonPhanBo);

public sealed record UpdateCapitalPlanRequest(
    [Range(0.01, double.MaxValue)] decimal SoVonPhanBo);

public sealed record UpdateCapitalPlanStatusRequest(
    [Required] TrangThaiKHV TrangThaiDich);

public sealed record EligibleAcceptanceDto(
    string MaNghiemThu,
    string MaHangMuc,
    string TenHangMuc,
    DateOnly NgayNghiemThu,
    decimal KhoiLuongNT,
    decimal DonGiaDuToan,
    decimal GiaTriDuDieuKien,
    decimal DaPhanBo,
    decimal ConLaiCoThePhanBo);

public sealed record DisbursementBasisDto(
    string MaNghiemThu,
    string MaHangMuc,
    string TenHangMuc,
    decimal SoTienCanCu);

public sealed record DisbursementDto(
    string MaGiaiNgan,
    string MaHopDong,
    string TenHopDong,
    string MaDuAn,
    string TenDuAn,
    TrangThaiDuAn TrangThaiDuAn,
    string MaKeHoachVon,
    int NamKeHoachVon,
    decimal SoTienGiaiNgan,
    string PhuongThucTT,
    TrangThaiGiaiNgan TrangThai,
    string? NoiDung,
    DateOnly NgayGiaiNgan,
    IReadOnlyList<DisbursementBasisDto> CanCus);

public sealed record DisbursementBasisItemRequest(
    [Required] string MaNghiemThu,
    [Range(0.01, double.MaxValue)] decimal SoTienCanCu);

public sealed record CreateDisbursementRequest(
    [Required] string MaHopDong,
    [Required] string MaKeHoachVon,
    [Range(0.01, double.MaxValue)] decimal SoTienGiaiNgan,
    [Required, MaxLength(50)] string PhuongThucTT,
    string? NoiDung,
    [Required] DateOnly NgayGiaiNgan,
    [Required, MinLength(1)] List<DisbursementBasisItemRequest> CanCus);

public sealed record UpdateDisbursementStatusRequest(
    [Required] TrangThaiGiaiNgan TrangThaiDich);
