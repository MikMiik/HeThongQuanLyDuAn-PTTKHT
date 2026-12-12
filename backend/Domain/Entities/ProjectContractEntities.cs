using QldaApi.Domain.Enums;
using QldaApi.Domain.Interfaces;

namespace QldaApi.Domain.Entities;

public class DuAn : IEntity
{
    public string MaDuAn { get; set; } = string.Empty;
    public string TenDuAn { get; set; } = string.Empty;
    public DateOnly NgayBatDau { get; set; }
    public DateOnly NgayKetThuc { get; set; }
    public string? DiaDiem { get; set; }
    public TrangThaiDuAn TrangThai { get; set; } = TrangThaiDuAn.ChuanBi;
    public decimal TongVonDuToan { get; set; }
    public string MaChuDauTu { get; set; } = string.Empty;
    public string MaPhong { get; set; } = string.Empty;

    public string Id => MaDuAn;

    public ChuDauTu ChuDauTu { get; set; } = null!;
    public PhongBan PhongBan { get; set; } = null!;
    public ICollection<PhanBo> PhanBos { get; set; } = new List<PhanBo>();
    public ICollection<KeHoachVon> KeHoachVons { get; set; } = new List<KeHoachVon>();
    public ICollection<HopDong> HopDongs { get; set; } = new List<HopDong>();
}

public class PhanBo : IEntity
{
    public string MaPhanBo { get; set; } = string.Empty;
    public string MaDuAn { get; set; } = string.Empty;
    public string MaThanhVien { get; set; } = string.Empty;
    public string VaiTro { get; set; } = string.Empty;
    public DateOnly NgayBatDau { get; set; }

    public string Id => MaPhanBo;

    public DuAn DuAn { get; set; } = null!;
    public ThanhVien ThanhVien { get; set; } = null!;
}

public class HopDong : IEntity
{
    public string MaHopDong { get; set; } = string.Empty;
    public string MaDuAn { get; set; } = string.Empty;
    public string MaNhaThau { get; set; } = string.Empty;
    public string TenHopDong { get; set; } = string.Empty;
    public decimal GiaTriHopDong { get; set; }
    public DateOnly NgayKy { get; set; }
    public DateOnly NgayHetHan { get; set; }

    public string Id => MaHopDong;

    public DuAn DuAn { get; set; } = null!;
    public NhaThau NhaThau { get; set; } = null!;
    public ICollection<HangMuc> HangMucs { get; set; } = new List<HangMuc>();
    public ICollection<GiaiNgan> GiaiNgans { get; set; } = new List<GiaiNgan>();

    public bool ConHieuLucTai(DateOnly ngay) => ngay >= NgayKy && ngay <= NgayHetHan;

    public bool SapHetHan(DateOnly today, int soNgay = 30) =>
        NgayHetHan >= today && NgayHetHan <= today.AddDays(soNgay);
}
