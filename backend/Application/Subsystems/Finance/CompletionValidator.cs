using Microsoft.EntityFrameworkCore;
using QldaApi.Application.Subsystems.Project;
using QldaApi.Domain.Enums;
using QldaApi.Infrastructure.Persistence;

namespace QldaApi.Application.Subsystems.Finance;

/// <summary>
/// Cai dat that DIP ICompletionValidator tai FinanceSubsystem (F3)
/// de kiem tra dieu kien HoanThanh va DongDuAn (BR-02) ma khong tao vong phu thuoc F2 <-> F3/F5.
/// </summary>
public class CompletionValidator : ICompletionValidator
{
    private readonly QldaDbContext _db;

    public CompletionValidator(QldaDbContext db)
    {
        _db = db;
    }

    public async Task<bool> CanCompleteProjectAsync(string maDuAn, CancellationToken cancellationToken = default)
    {
        var workItemQuery = _db.HangMucs
            .AsNoTracking()
            .Where(hm => hm.HopDong.MaDuAn == maDuAn);

        var totalItems = await workItemQuery.CountAsync(cancellationToken);
        if (totalItems == 0)
            return false;

        var hasIncompleteItem = await workItemQuery
            .AnyAsync(hm => hm.TrangThai != TrangThaiHangMuc.HoanThanh, cancellationToken);
        if (hasIncompleteItem)
            return false;

        var hasPendingDisbursement = await HasPendingDisbursementsAsync(maDuAn, cancellationToken);
        return !hasPendingDisbursement;
    }

    public async Task<bool> HasPendingDisbursementsAsync(string maDuAn, CancellationToken cancellationToken = default)
    {
        return await _db.GiaiNgans
            .AsNoTracking()
            .AnyAsync(
                gn => gn.HopDong.MaDuAn == maDuAn && gn.TrangThai == TrangThaiGiaiNgan.DangXuLy,
                cancellationToken);
    }
}
