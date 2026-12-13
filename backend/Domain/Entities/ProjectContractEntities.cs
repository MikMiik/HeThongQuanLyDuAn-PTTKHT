using QldaApi.Domain.Enums;
using QldaApi.Domain.Exceptions;
using QldaApi.Domain.Interfaces;
using QldaApi.Domain.States;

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

    public IDuAnState GetState() => DuAnStateFactory.Create(TrangThai);

    public bool ChoPhepChinhSua() => GetState().CanEdit();
    public bool ChoPhepXoa() => GetState().CanDelete();
    public bool ChoPhepLapKeHoachVaKyHD() => GetState().CanPlanCapitalAndSignContract();
    public bool ChoPhepThiCongVaNghiemThu() => GetState().CanConstructAndAccept();
    public bool ChoPhepGiaiNgan() => GetState().CanDisburse();
    public bool ChoPhepCapNhatGiaiNgan() => GetState().CanUpdateDisbursementStatus();

    public IReadOnlyList<TrangThaiDuAn> GetAllowedTransitions(VaiTroHeThong vaiTro)
    {
        var state = GetState();
        return Enum.GetValues<TrangThaiDuAn>()
            .Where(target => target != TrangThai && state.CanTransitionTo(target, vaiTro, duDieuKienHoanThanh: true))
            .ToList();
    }

    public void ChuyenTrangThai(TrangThaiDuAn target, VaiTroHeThong vaiTro, bool duDieuKienHoanThanh)
    {
        var state = GetState();
        if (!state.CanTransitionTo(target, vaiTro, duDieuKienHoanThanh))
        {
            if (TrangThai == TrangThaiDuAn.DangThucHien && target == TrangThaiDuAn.HoanThanh && vaiTro == VaiTroHeThong.LanhDao && !duDieuKienHoanThanh)
                throw new DomainValidationException(
                    "Project cannot be completed: requires at least 1 work item, 100% work items completed, and no pending disbursements.",
                    400);

            if (TrangThai == TrangThaiDuAn.TamDung && target == TrangThaiDuAn.DongDuAn && vaiTro == VaiTroHeThong.LanhDao && !duDieuKienHoanThanh)
                throw new DomainValidationException(
                    "Project cannot be closed while pending disbursements still exist.",
                    400);

            throw new DomainValidationException(
                $"Transition from {TrangThai} to {target} is not allowed for role {vaiTro}.",
                400);
        }

        TrangThai = target;
    }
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
