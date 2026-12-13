namespace QldaApi.Application.Subsystems.Project;

/// <summary>
/// Stub tam thoi cho Phase 3 truoc khi FinanceSubsystem (Phase 5) cai dat that
/// kiem tra hang muc HoanThanh va GiaiNgan DangXuLy (BR-02).
/// </summary>
public class DefaultCompletionValidator : ICompletionValidator
{
    public Task<bool> CanCompleteProjectAsync(string maDuAn, CancellationToken cancellationToken = default) =>
        Task.FromResult(false);

    public Task<bool> HasPendingDisbursementsAsync(string maDuAn, CancellationToken cancellationToken = default) =>
        Task.FromResult(false);
}
