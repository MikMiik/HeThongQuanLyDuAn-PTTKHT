namespace QldaApi.Application.Subsystems.AccountAuth
{
    public interface IAuthService { }
}

namespace QldaApi.Application.Subsystems.Project
{
    public interface IProjectService { }

    /// <summary>
    /// DIP interface dinh nghia tai ProjectSubsystem (F2), cai dat boi FinanceSubsystem (F3)
    /// de tranh phu thuoc vong khi kiem tra dieu kien HoanThanh / DongDuAn (BR-02).
    /// </summary>
    public interface ICompletionValidator
    {
        Task<bool> CanCompleteProjectAsync(string maDuAn, CancellationToken cancellationToken = default);
        Task<bool> HasPendingDisbursementsAsync(string maDuAn, CancellationToken cancellationToken = default);
    }
}

namespace QldaApi.Application.Subsystems.Finance
{
    public interface IFinanceService { }
}

namespace QldaApi.Application.Subsystems.PartnerContract
{
    public interface IContractService { }
}

namespace QldaApi.Application.Subsystems.Construction
{
    public interface IConstructionService { }
}

namespace QldaApi.Application.Subsystems.HR
{
    public interface IHRService { }
}

namespace QldaApi.Application.Subsystems.Reporting
{
    public interface IReportService { }
}
