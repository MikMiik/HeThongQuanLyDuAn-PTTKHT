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
    public interface IReportService { }
}
