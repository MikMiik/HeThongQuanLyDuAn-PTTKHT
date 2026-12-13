using QldaApi.Domain.Enums;

namespace QldaApi.Application.Subsystems.AccountAuth
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
        Task<AuthUserDto> GetCurrentUserAsync(string maTaiKhoan, CancellationToken cancellationToken = default);
        Task ChangePasswordAsync(string maTaiKhoan, ChangePasswordRequest request, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<AccountItemDto>> GetAccountsAsync(
            string? search,
            VaiTroHeThong? vaiTro,
            bool? trangThai,
            CancellationToken cancellationToken = default);
        Task<AccountItemDto> CreateAccountAsync(CreateAccountRequest request, CancellationToken cancellationToken = default);
        Task<AccountItemDto> AssignRoleAsync(
            string maTaiKhoan,
            VaiTroHeThong vaiTro,
            string currentAccountId,
            CancellationToken cancellationToken = default);
        Task<AccountItemDto> SetLockStatusAsync(
            string maTaiKhoan,
            bool locked,
            string currentAccountId,
            CancellationToken cancellationToken = default);
        Task ResetPasswordAsync(string maTaiKhoan, string matKhauMoi, CancellationToken cancellationToken = default);
    }
}

namespace QldaApi.Application.Subsystems.Project
{
    public interface IProjectService
    {
        Task<IReadOnlyList<ProjectListItemDto>> GetProjectsAsync(
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            string? search,
            string? maChuDauTu,
            int? nam,
            TrangThaiDuAn? trangThai,
            CancellationToken cancellationToken = default);
        Task<ProjectDetailDto> GetProjectByIdAsync(
            string id,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<ProjectDetailDto> CreateProjectAsync(
            CreateProjectRequest request,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<ProjectDetailDto> UpdateProjectAsync(
            string id,
            UpdateProjectRequest request,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task DeleteProjectAsync(
            string id,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<ProjectDetailDto> TransitionStatusAsync(
            string id,
            TrangThaiDuAn targetStatus,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
    }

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
    public interface IFinanceService
    {
        Task<IReadOnlyList<CapitalPlanDto>> GetCapitalPlansAsync(
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            string? maDuAn,
            int? nam,
            TrangThaiKHV? trangThai,
            CancellationToken cancellationToken = default);
        Task<CapitalPlanDto> CreateCapitalPlanAsync(
            CreateCapitalPlanRequest request,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<CapitalPlanDto> UpdateCapitalPlanAsync(
            string id,
            UpdateCapitalPlanRequest request,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<CapitalPlanDto> UpdateCapitalPlanStatusAsync(
            string id,
            TrangThaiKHV targetStatus,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<EligibleAcceptanceDto>> GetEligibleAcceptancesAsync(
            string maHopDong,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DisbursementDto>> GetDisbursementsAsync(
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            string? maDuAn,
            string? maHopDong,
            string? maKeHoachVon,
            TrangThaiGiaiNgan? trangThai,
            CancellationToken cancellationToken = default);
        Task<DisbursementDto> GetDisbursementByIdAsync(
            string id,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<DisbursementDto> CreateDisbursementAsync(
            CreateDisbursementRequest request,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<DisbursementDto> UpdateDisbursementStatusAsync(
            string id,
            TrangThaiGiaiNgan targetStatus,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
    }
}

namespace QldaApi.Application.Subsystems.PartnerContract
{
    public interface IPartnerService
    {
        Task<IReadOnlyList<InvestorDto>> GetInvestorsAsync(string? search, CancellationToken cancellationToken = default);
        Task<InvestorDto> CreateInvestorAsync(InvestorRequest request, CancellationToken cancellationToken = default);
        Task<InvestorDto> UpdateInvestorAsync(string id, InvestorRequest request, CancellationToken cancellationToken = default);
        Task DeleteInvestorAsync(string id, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ContractorDto>> GetContractorsAsync(string? search, CancellationToken cancellationToken = default);
        Task<ContractorDto> CreateContractorAsync(ContractorRequest request, CancellationToken cancellationToken = default);
        Task<ContractorDto> UpdateContractorAsync(string id, ContractorRequest request, CancellationToken cancellationToken = default);
        Task DeleteContractorAsync(string id, CancellationToken cancellationToken = default);
    }

    public interface IContractService
    {
        Task<IReadOnlyList<ContractDto>> GetContractsAsync(
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            string? search,
            string? maDuAn,
            string? maNhaThau,
            string? hanHopDong,
            CancellationToken cancellationToken = default);
        Task<ContractDto> CreateContractAsync(
            CreateContractRequest request,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<ContractDto> UpdateContractAsync(
            string id,
            UpdateContractRequest request,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task DeleteContractAsync(
            string id,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
    }
}

namespace QldaApi.Application.Subsystems.Construction
{
    public interface IConstructionService
    {
        Task<IReadOnlyList<WorkItemDto>> GetWorkItemsByContractAsync(
            string maHopDong,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<WorkItemDto> CreateWorkItemAsync(
            string maHopDong,
            WorkItemRequest request,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<WorkItemDto> UpdateWorkItemAsync(
            string maHopDong,
            string maHangMuc,
            WorkItemRequest request,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task DeleteWorkItemAsync(
            string maHopDong,
            string maHangMuc,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<WorkItemDto> UpdateWorkItemStatusAsync(
            string maHangMuc,
            TrangThaiHangMuc targetStatus,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DailyLogDto>> GetDailyLogsAsync(
            string maHangMuc,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<DailyLogDto> CreateDailyLogAsync(
            string maHangMuc,
            CreateDailyLogRequest request,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<IReadOnlyList<AcceptanceDto>> GetAcceptancesAsync(
            string maHangMuc,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<AcceptanceDto> CreateAcceptanceAsync(
            string maHangMuc,
            AcceptanceRequest request,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<AcceptanceDto> UpdateAcceptanceAsync(
            string id,
            AcceptanceRequest request,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task DeleteAcceptanceAsync(
            string id,
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
    }
}

namespace QldaApi.Application.Subsystems.HR
{
    public interface IHRService
    {
        Task<IReadOnlyList<DepartmentDto>> GetDepartmentsAsync(string? search, CancellationToken cancellationToken = default);
        Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentRequest request, CancellationToken cancellationToken = default);
        Task<DepartmentDto> UpdateDepartmentAsync(string maPhong, UpdateDepartmentRequest request, CancellationToken cancellationToken = default);
        Task DeleteDepartmentAsync(string maPhong, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<MemberDto>> GetMembersAsync(
            string? search,
            string? maPhongBan,
            bool? chuaCoTaiKhoan,
            CancellationToken cancellationToken = default);
        Task<MemberDto> CreateMemberAsync(CreateMemberRequest request, CancellationToken cancellationToken = default);
        Task<MemberDto> UpdateMemberAsync(string maThanhVien, UpdateMemberRequest request, CancellationToken cancellationToken = default);
        Task DeleteMemberAsync(string maThanhVien, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<AssignmentDto>> GetProjectAssignmentsAsync(string maDuAn, CancellationToken cancellationToken = default);
        Task<AssignmentDto> CreateAssignmentAsync(CreateAssignmentRequest request, CancellationToken cancellationToken = default);
        Task DeleteAssignmentAsync(string maPhanBo, CancellationToken cancellationToken = default);
    }
}

namespace QldaApi.Application.Subsystems.Reporting
{
    public interface IReportService
    {
        Task<DashboardDto> GetDashboardAsync(
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<IReadOnlyList<CapitalByInvestorDto>> GetCapitalByInvestorAsync(
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<IReadOnlyList<QuarterlyDisbursementDto>> GetQuarterlyDisbursementAsync(
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            int year,
            CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ProjectProgressReportDto>> GetProjectProgressAsync(
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            string? maChuDauTu,
            CancellationToken cancellationToken = default);
        Task<IReadOnlyList<FailedWorkItemReportDto>> GetFailedWorkItemsAsync(
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ContractorCompletionReportDto>> GetContractorCompletionAsync(
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ExpiringContractReportDto>> GetExpiringContractsAsync(
            QldaApi.Application.Common.CurrentUserInfo currentUser,
            int days,
            CancellationToken cancellationToken = default);
    }
}
