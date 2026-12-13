using System.ComponentModel.DataAnnotations;
using QldaApi.Domain.Enums;

namespace QldaApi.Application.Subsystems.PartnerContract;

public sealed record ContractDto(
    string MaHopDong,
    string MaDuAn,
    string TenDuAn,
    TrangThaiDuAn TrangThaiDuAn,
    string MaNhaThau,
    string TenNhaThau,
    string TenHopDong,
    decimal GiaTriHopDong,
    DateOnly NgayKy,
    DateOnly NgayHetHan,
    decimal TongThanhTienHangMuc,
    decimal DaGiaiNgan,
    decimal GiaTriConLai,
    int SoHangMuc,
    bool SapHetHan,
    bool QuaHan,
    int SoNgayConLai);

public sealed record CreateContractRequest(
    [Required] string MaDuAn,
    [Required] string MaNhaThau,
    [Required, MaxLength(150)] string TenHopDong,
    [Range(0.01, double.MaxValue)] decimal GiaTriHopDong,
    [Required] DateOnly NgayKy,
    [Required] DateOnly NgayHetHan);

public sealed record UpdateContractRequest(
    [Required] string MaNhaThau,
    [Required, MaxLength(150)] string TenHopDong,
    [Range(0.01, double.MaxValue)] decimal GiaTriHopDong,
    [Required] DateOnly NgayKy,
    [Required] DateOnly NgayHetHan);
