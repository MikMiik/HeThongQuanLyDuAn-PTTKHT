using QldaApi.Domain.Interfaces;

namespace QldaApi.Domain.Entities;

public abstract class DoiTac : IEntity
{
    public abstract string Id { get; }
    public string MaSoThue { get; set; } = string.Empty;
    public string? DiaChi { get; set; }
    public string? SoDienThoai { get; set; }
    public string? Email { get; set; }
    public string? NguoiDaiDien { get; set; }
}

public class ChuDauTu : DoiTac
{
    public string MaChuDauTu { get; set; } = string.Empty;
    public string TenChuDauTu { get; set; } = string.Empty;

    public override string Id => MaChuDauTu;

    public ICollection<DuAn> DuAns { get; set; } = new List<DuAn>();
}

public class NhaThau : DoiTac
{
    public string MaNhaThau { get; set; } = string.Empty;
    public string TenNhaThau { get; set; } = string.Empty;
    public string? LinhVuc { get; set; }

    public override string Id => MaNhaThau;

    public ICollection<HopDong> HopDongs { get; set; } = new List<HopDong>();
}
