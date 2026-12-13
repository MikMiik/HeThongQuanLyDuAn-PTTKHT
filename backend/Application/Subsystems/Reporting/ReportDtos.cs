using QldaApi.Domain.Enums;

namespace QldaApi.Application.Subsystems.Reporting;

public sealed record StatusCountDto(TrangThaiDuAn TrangThai, int SoLuong);

public sealed record RecentProjectSummaryDto(
    string MaDuAn,
    string TenDuAn,
    string TenChuDauTu,
    TrangThaiDuAn TrangThai,
    decimal TongVonDuToan,
    decimal DaGiaiNganThanhCong);

public sealed record DashboardDto(
    int TongSoDuAn,
    decimal TongVonDuToan,
    decimal TongThucChi,
    decimal TongDangXuLy,
    int SoHopDongSapHetHan,
    int SoHopDongQuaHan,
    IReadOnlyList<StatusCountDto> DuAnTheoTrangThai,
    IReadOnlyList<QuarterlyDisbursementDto> GiaiNganTheoQuy,
    IReadOnlyList<RecentProjectSummaryDto> DuAnGanDay,
    IReadOnlyList<ExpiringContractReportDto> HopDongCanhBao);

public sealed record CapitalByInvestorDto(
    string MaChuDauTu,
    string TenChuDauTu,
    int SoDuAn,
    decimal TongVonDuToan,
    decimal TongThucChi,
    decimal TongDangXuLy);

public sealed record QuarterlyDisbursementDto(
    int Quy,
    int Nam,
    decimal ThanhCong,
    decimal DangXuLy,
    int SoDotThanhCong,
    int SoDotDangXuLy);

public sealed record ProjectProgressReportDto(
    string MaDuAn,
    string TenDuAn,
    string TenChuDauTu,
    TrangThaiDuAn TrangThai,
    decimal TongVonDuToan,
    decimal DaGiaiNganThanhCong,
    decimal DangXuLy,
    decimal TyLeThucChi);

public sealed record FailedWorkItemReportDto(
    string MaNghiemThu,
    DateOnly NgayNghiemThu,
    string MaHangMuc,
    string TenHangMuc,
    string MaHopDong,
    string MaDuAn,
    string TenDuAn,
    string TenNhaThau,
    decimal KhoiLuongNT,
    decimal HaoHut);

public sealed record ContractorCompletionReportDto(
    string MaNhaThau,
    string TenNhaThau,
    int SoHopDong,
    int SoHangMucHoanThanh,
    int TongSoHangMuc,
    decimal TyLeHoanThanh,
    string? GhiChu);

public sealed record ExpiringContractReportDto(
    string MaHopDong,
    string TenHopDong,
    string MaDuAn,
    string TenDuAn,
    string TenNhaThau,
    decimal GiaTriHopDong,
    DateOnly NgayHetHan,
    int SoNgayConLai,
    string TinhTrang);
