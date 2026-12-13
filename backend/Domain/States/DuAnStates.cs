using QldaApi.Domain.Enums;

namespace QldaApi.Domain.States;

public abstract class DuAnStateBase : IDuAnState
{
    public abstract TrangThaiDuAn TrangThai { get; }
    public virtual bool CanTransitionTo(TrangThaiDuAn target, VaiTroHeThong vaiTro, bool duDieuKienHoanThanh) => false;
    public virtual bool CanEdit() => false;
    public virtual bool CanDelete() => false;
    public virtual bool CanPlanCapitalAndSignContract() => false;
    public virtual bool CanConstructAndAccept() => false;
    public virtual bool CanDisburse() => false;
    public virtual bool CanUpdateDisbursementStatus() => false;
}

public sealed class ChuanBiState : DuAnStateBase
{
    public override TrangThaiDuAn TrangThai => TrangThaiDuAn.ChuanBi;
    public override bool CanEdit() => true;
    public override bool CanDelete() => true;

    public override bool CanTransitionTo(TrangThaiDuAn target, VaiTroHeThong vaiTro, bool duDieuKienHoanThanh) =>
        target == TrangThaiDuAn.DeXuat && vaiTro == VaiTroHeThong.TruongPhong;
}

public sealed class DeXuatState : DuAnStateBase
{
    public override TrangThaiDuAn TrangThai => TrangThaiDuAn.DeXuat;
    public override bool CanEdit() => true;

    public override bool CanTransitionTo(TrangThaiDuAn target, VaiTroHeThong vaiTro, bool duDieuKienHoanThanh) =>
        target == TrangThaiDuAn.LapKeHoach && vaiTro == VaiTroHeThong.TruongPhong;
}

public sealed class LapKeHoachState : DuAnStateBase
{
    public override TrangThaiDuAn TrangThai => TrangThaiDuAn.LapKeHoach;
    public override bool CanEdit() => true;

    public override bool CanTransitionTo(TrangThaiDuAn target, VaiTroHeThong vaiTro, bool duDieuKienHoanThanh) =>
        vaiTro == VaiTroHeThong.LanhDao &&
        (target == TrangThaiDuAn.PheDuyet || target == TrangThaiDuAn.ChuanBi);
}

public sealed class PheDuyetState : DuAnStateBase
{
    public override TrangThaiDuAn TrangThai => TrangThaiDuAn.PheDuyet;
    public override bool CanEdit() => true;
    public override bool CanPlanCapitalAndSignContract() => true;

    public override bool CanTransitionTo(TrangThaiDuAn target, VaiTroHeThong vaiTro, bool duDieuKienHoanThanh) =>
        target == TrangThaiDuAn.DangThucHien && vaiTro == VaiTroHeThong.LanhDao;
}

public sealed class DangThucHienState : DuAnStateBase
{
    public override TrangThaiDuAn TrangThai => TrangThaiDuAn.DangThucHien;
    public override bool CanEdit() => true;
    public override bool CanPlanCapitalAndSignContract() => true;
    public override bool CanConstructAndAccept() => true;
    public override bool CanDisburse() => true;
    public override bool CanUpdateDisbursementStatus() => true;

    public override bool CanTransitionTo(TrangThaiDuAn target, VaiTroHeThong vaiTro, bool duDieuKienHoanThanh)
    {
        if (vaiTro != VaiTroHeThong.LanhDao) return false;
        if (target == TrangThaiDuAn.TamDung) return true;
        if (target == TrangThaiDuAn.HoanThanh) return duDieuKienHoanThanh;
        return false;
    }
}

public sealed class TamDungState : DuAnStateBase
{
    public override TrangThaiDuAn TrangThai => TrangThaiDuAn.TamDung;
    public override bool CanUpdateDisbursementStatus() => true;

    public override bool CanTransitionTo(TrangThaiDuAn target, VaiTroHeThong vaiTro, bool duDieuKienHoanThanh)
    {
        if (vaiTro != VaiTroHeThong.LanhDao) return false;
        if (target == TrangThaiDuAn.DangThucHien) return true;
        if (target == TrangThaiDuAn.DongDuAn) return duDieuKienHoanThanh;
        return false;
    }
}

public sealed class HoanThanhState : DuAnStateBase
{
    public override TrangThaiDuAn TrangThai => TrangThaiDuAn.HoanThanh;

    public override bool CanTransitionTo(TrangThaiDuAn target, VaiTroHeThong vaiTro, bool duDieuKienHoanThanh) =>
        target == TrangThaiDuAn.DongDuAn && vaiTro == VaiTroHeThong.LanhDao;
}

public sealed class DongDuAnState : DuAnStateBase
{
    public override TrangThaiDuAn TrangThai => TrangThaiDuAn.DongDuAn;
}

public static class DuAnStateFactory
{
    private static readonly IReadOnlyDictionary<TrangThaiDuAn, IDuAnState> States =
        new Dictionary<TrangThaiDuAn, IDuAnState>
        {
            [TrangThaiDuAn.ChuanBi] = new ChuanBiState(),
            [TrangThaiDuAn.DeXuat] = new DeXuatState(),
            [TrangThaiDuAn.LapKeHoach] = new LapKeHoachState(),
            [TrangThaiDuAn.PheDuyet] = new PheDuyetState(),
            [TrangThaiDuAn.DangThucHien] = new DangThucHienState(),
            [TrangThaiDuAn.TamDung] = new TamDungState(),
            [TrangThaiDuAn.HoanThanh] = new HoanThanhState(),
            [TrangThaiDuAn.DongDuAn] = new DongDuAnState()
        };

    public static IDuAnState Create(TrangThaiDuAn trangThai) =>
        States.TryGetValue(trangThai, out var state)
            ? state
            : throw new ArgumentOutOfRangeException(nameof(trangThai), trangThai, "Unsupported project status.");
}
