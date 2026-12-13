using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QldaApi.Application.Common;
using QldaApi.Application.Subsystems.Reporting;
using QldaApi.Domain.Enums;

namespace QldaApi.Presentation.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<ApiResponse<DashboardDto>>> GetDashboard(CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var data = await _reportService.GetDashboardAsync(currentUser, cancellationToken);
        return Ok(ApiResponse<DashboardDto>.Ok(data));
    }

    [HttpGet("capital-by-investor")]
    [Authorize(Roles = $"{nameof(VaiTroHeThong.LanhDao)},{nameof(VaiTroHeThong.TruongPhong)}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CapitalByInvestorDto>>>> GetCapitalByInvestor(
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var data = await _reportService.GetCapitalByInvestorAsync(currentUser, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<CapitalByInvestorDto>>.Ok(data));
    }

    [HttpGet("quarterly-disbursement")]
    [Authorize(Roles = $"{nameof(VaiTroHeThong.LanhDao)},{nameof(VaiTroHeThong.TruongPhong)}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<QuarterlyDisbursementDto>>>> GetQuarterlyDisbursement(
        [FromQuery] int? year,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var targetYear = year ?? DateTime.UtcNow.Year;
        var data = await _reportService.GetQuarterlyDisbursementAsync(currentUser, targetYear, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<QuarterlyDisbursementDto>>.Ok(data));
    }

    [HttpGet("project-progress")]
    [Authorize(Roles = $"{nameof(VaiTroHeThong.LanhDao)},{nameof(VaiTroHeThong.TruongPhong)}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ProjectProgressReportDto>>>> GetProjectProgress(
        [FromQuery] string? maChuDauTu,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var data = await _reportService.GetProjectProgressAsync(currentUser, maChuDauTu, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<ProjectProgressReportDto>>.Ok(data));
    }

    [HttpGet("failed-work-items")]
    [Authorize(Roles = $"{nameof(VaiTroHeThong.LanhDao)},{nameof(VaiTroHeThong.TruongPhong)}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<FailedWorkItemReportDto>>>> GetFailedWorkItems(
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var data = await _reportService.GetFailedWorkItemsAsync(currentUser, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<FailedWorkItemReportDto>>.Ok(data));
    }

    [HttpGet("contractor-completion")]
    [Authorize(Roles = $"{nameof(VaiTroHeThong.LanhDao)},{nameof(VaiTroHeThong.TruongPhong)}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ContractorCompletionReportDto>>>> GetContractorCompletion(
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var data = await _reportService.GetContractorCompletionAsync(currentUser, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<ContractorCompletionReportDto>>.Ok(data));
    }

    [HttpGet("expiring-contracts")]
    [Authorize(Roles = $"{nameof(VaiTroHeThong.LanhDao)},{nameof(VaiTroHeThong.TruongPhong)}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ExpiringContractReportDto>>>> GetExpiringContracts(
        [FromQuery] int days = 30,
        CancellationToken cancellationToken = default)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var data = await _reportService.GetExpiringContractsAsync(currentUser, days, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<ExpiringContractReportDto>>.Ok(data));
    }
}
