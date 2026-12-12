using QldaApi.Domain.Enums;

namespace QldaApi.Domain.States;

/// <summary>
/// State Pattern interface cho vong doi 8 trang thai DuAn (Bang 2 bao cao).
/// Cac lop trang thai cu the se duoc cai dat chi tiet o Phase 3.
/// </summary>
public interface IDuAnState
{
    TrangThaiDuAn TrangThai { get; }
    bool CanTransitionTo(TrangThaiDuAn target, VaiTroHeThong vaiTro, bool duDieuKienHoanThanh);
    bool CanEdit();
    bool CanDelete();
    bool CanPlanCapitalAndSignContract();
    bool CanConstructAndAccept();
    bool CanDisburse();
    bool CanUpdateDisbursementStatus();
}
