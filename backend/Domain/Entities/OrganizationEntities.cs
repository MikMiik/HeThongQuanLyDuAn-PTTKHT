using QldaApi.Domain.Enums;
using QldaApi.Domain.Interfaces;

namespace QldaApi.Domain.Entities;

public class PhongBan : IEntity
{
    public string MaPhong { get; set; } = string.Empty;
    public string TenPhong { get; set; } = string.Empty;
    public string? TruongPhong { get; set; }

    public string Id => MaPhong;

    public ThanhVien? TruongPhongNav { get; set; }
    public ICollection<ThanhVien> ThanhViens { get; set; } = new List<ThanhVien>();
    public ICollection<DuAn> DuAns { get; set; } = new List<DuAn>();
}

public class ThanhVien : IEntity
{
    public string MaThanhVien { get; set; } = string.Empty;
    public string MaPhongBan { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string? SoDienThoai { get; set; }

    public string Id => MaThanhVien;

    public PhongBan PhongBan { get; set; } = null!;
    public TaiKhoan? TaiKhoan { get; set; }
    public ICollection<PhanBo> PhanBos { get; set; } = new List<PhanBo>();
}

public class TaiKhoan : IEntity
{
    public string MaTaiKhoan { get; set; } = string.Empty;
    public string MaThanhVien { get; set; } = string.Empty;
    public string TenDangNhap { get; set; } = string.Empty;
    public string MatKhauHash { get; set; } = string.Empty;
    public VaiTroHeThong VaiTroHeThong { get; set; } = VaiTroHeThong.ThanhVien;
    public bool TrangThai { get; set; } = true;
    public int SoLanSai { get; set; }
    public DateTime? KhoaDen { get; set; }

    public string Id => MaTaiKhoan;

    public ThanhVien ThanhVien { get; set; } = null!;

    public bool DangBiKhoaTam(DateTime utcNow) => KhoaDen.HasValue && KhoaDen.Value > utcNow;

    public void GhiNhanDangNhapSai(DateTime utcNow)
    {
        SoLanSai++;
        if (SoLanSai >= 5)
        {
            KhoaDen = utcNow.AddMinutes(15);
            SoLanSai = 0;
        }
    }

    public void ResetDangNhapSai()
    {
        SoLanSai = 0;
        KhoaDen = null;
    }

    public void KhoaTaiKhoan() => TrangThai = false;

    public void MoKhoa()
    {
        TrangThai = true;
        ResetDangNhapSai();
    }
}
