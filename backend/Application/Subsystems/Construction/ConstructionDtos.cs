using System.ComponentModel.DataAnnotations;
using QldaApi.Domain.Enums;

namespace QldaApi.Application.Subsystems.Construction;

public sealed record WorkItemDto(
    string MaHangMuc,
    string MaHopDong,
    string TenHangMuc,
    decimal KhoiLuongDuToan,
    decimal DonGiaDuToan,
    decimal ThanhTien,
    TrangThaiHangMuc TrangThai,
    decimal TongKhoiLuongDat,
    decimal TyLeHoanThanh,
    int SoNhatKy,
    int SoNghiemThu);

public sealed record WorkItemRequest(
    [Required, MaxLength(150)] string TenHangMuc,
    [Range(0.01, double.MaxValue)] decimal KhoiLuongDuToan,
    [Range(0, double.MaxValue)] decimal DonGiaDuToan);

public sealed record UpdateWorkItemStatusRequest(
    [Required] TrangThaiHangMuc TrangThai);

public sealed record DailyLogDto(
    string MaNhatKy,
    string MaHangMuc,
    DateOnly NgayGhi,
    string NoiDung);

public sealed record CreateDailyLogRequest(
    [Required] DateOnly NgayGhi,
    [Required] string NoiDung);

public sealed record AcceptanceDto(
    string MaNghiemThu,
    string MaHangMuc,
    DateOnly NgayNghiemThu,
    KetQuaNghiemThu KetQua,
    decimal KhoiLuongNT,
    decimal HaoHut,
    decimal GiaTriDuDieuKien,
    bool DaLamCanCu);

public sealed record AcceptanceRequest(
    [Required] DateOnly NgayNghiemThu,
    [Required] KetQuaNghiemThu KetQua,
    [Range(0.01, double.MaxValue)] decimal KhoiLuongNT,
    [Range(0, double.MaxValue)] decimal HaoHut);
