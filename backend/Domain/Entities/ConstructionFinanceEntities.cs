using QldaApi.Domain.Enums;
using QldaApi.Domain.Interfaces;

namespace QldaApi.Domain.Entities;

public class HangMuc : IEntity
{
    public string MaHangMuc { get; set; } = string.Empty;
    public string MaHopDong { get; set; } = string.Empty;
    public string TenHangMuc { get; set; } = string.Empty;
    public decimal KhoiLuongDuToan { get; set; }
    public decimal DonGiaDuToan { get; set; }
    public TrangThaiHangMuc TrangThai { get; set; } = TrangThaiHangMuc.ChuaThiCong;

    public string Id => MaHangMuc;

    public HopDong HopDong { get; set; } = null!;
    public ICollection<NghiemThu> NghiemThus { get; set; } = new List<NghiemThu>();
    public ICollection<NhatKy> NhatKys { get; set; } = new List<NhatKy>();

    public decimal TinhThanhTien() => Math.Round(KhoiLuongDuToan * DonGiaDuToan, 2, MidpointRounding.AwayFromZero);
}

public class NghiemThu : IEntity
{
    public string MaNghiemThu { get; set; } = string.Empty;
    public string MaHangMuc { get; set; } = string.Empty;
    public DateOnly NgayNghiemThu { get; set; }
    public KetQuaNghiemThu KetQua { get; set; }
    public decimal KhoiLuongNT { get; set; }
    public decimal HaoHut { get; set; }
    public string? GhiChu { get; set; }

    public string Id => MaNghiemThu;

    public HangMuc HangMuc { get; set; } = null!;
    public ICollection<CanCuGiaiNgan> CanCuGiaiNgans { get; set; } = new List<CanCuGiaiNgan>();

    public bool LaCanCuHopLe() => KetQua == KetQuaNghiemThu.Dat;

    public decimal TinhGiaTriDuDieuKien(decimal donGia) =>
        Math.Round(KhoiLuongNT * donGia, 2, MidpointRounding.AwayFromZero);
}

public class NhatKy : IEntity
{
    public string MaNhatKy { get; set; } = string.Empty;
    public string MaHangMuc { get; set; } = string.Empty;
    public DateOnly NgayGhi { get; set; }
    public string NoiDung { get; set; } = string.Empty;

    public string Id => MaNhatKy;

    public HangMuc HangMuc { get; set; } = null!;
}

public class KeHoachVon : IEntity
{
    public string MaKeHoachVon { get; set; } = string.Empty;
    public string MaDuAn { get; set; } = string.Empty;
    public int Nam { get; set; }
    public decimal SoVonPhanBo { get; set; }
    public TrangThaiKHV TrangThai { get; set; } = TrangThaiKHV.Nhap;

    public string Id => MaKeHoachVon;

    public DuAn DuAn { get; set; } = null!;
    public ICollection<GiaiNgan> GiaiNgans { get; set; } = new List<GiaiNgan>();
}

public class GiaiNgan : IEntity
{
    public string MaGiaiNgan { get; set; } = string.Empty;
    public string MaHopDong { get; set; } = string.Empty;
    public string MaKeHoachVon { get; set; } = string.Empty;
    public decimal SoTienGiaiNgan { get; set; }
    public string PhuongThucTT { get; set; } = string.Empty;
    public TrangThaiGiaiNgan TrangThai { get; set; } = TrangThaiGiaiNgan.DangXuLy;
    public string? NoiDung { get; set; }
    public DateOnly NgayGiaiNgan { get; set; }

    public string Id => MaGiaiNgan;

    public HopDong HopDong { get; set; } = null!;
    public KeHoachVon KeHoachVon { get; set; } = null!;
    public ICollection<CanCuGiaiNgan> CanCuGiaiNgans { get; set; } = new List<CanCuGiaiNgan>();

    public bool CoTinhVaoHanMuc() => TrangThai != TrangThaiGiaiNgan.GiaoDichLoi;
}

public class CanCuGiaiNgan
{
    public string MaGiaiNgan { get; set; } = string.Empty;
    public string MaNghiemThu { get; set; } = string.Empty;
    public decimal SoTienCanCu { get; set; }

    public GiaiNgan GiaiNgan { get; set; } = null!;
    public NghiemThu NghiemThu { get; set; } = null!;
}
