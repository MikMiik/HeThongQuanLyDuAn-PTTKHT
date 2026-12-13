using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QldaApi.Application.Common;
using QldaApi.Application.Subsystems.Finance;
using QldaApi.Domain.Enums;

namespace QldaApi.Presentation.Controllers;

[ApiController]
[Authorize(Roles = $"{nameof(VaiTroHeThong.LanhDao)},{nameof(VaiTroHeThong.TruongPhong)},{nameof(VaiTroHeThong.CanBoDuAn)}")]
public class DisbursementsController : ControllerBase
{
    private readonly IFinanceService _financeService;

    public DisbursementsController(IFinanceService financeService)
    {
        _financeService = financeService;
    }

    [HttpGet("api/disbursements")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<DisbursementDto>>>> GetAll(
        [FromQuery] string? maDuAn,
        [FromQuery] string? maHopDong,
        [FromQuery] string? maKeHoachVon,
        [FromQuery] TrangThaiGiaiNgan? trangThai,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var items = await _financeService.GetDisbursementsAsync(
            currentUser, maDuAn, maHopDong, maKeHoachVon, trangThai, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<DisbursementDto>>.Ok(items));
    }

    [HttpGet("api/disbursements/{id}")]
    public async Task<ActionResult<ApiResponse<DisbursementDto>>> GetById(
        string id,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var item = await _financeService.GetDisbursementByIdAsync(id, currentUser, cancellationToken);
        return Ok(ApiResponse<DisbursementDto>.Ok(item));
    }

    [HttpGet("api/contracts/{hdId}/eligible-acceptances")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<EligibleAcceptanceDto>>>> GetEligibleAcceptances(
        string hdId,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var items = await _financeService.GetEligibleAcceptancesAsync(hdId, currentUser, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<EligibleAcceptanceDto>>.Ok(items));
    }

    [HttpPost("api/disbursements")]
    [Authorize(Roles = nameof(VaiTroHeThong.CanBoDuAn))]
    public async Task<ActionResult<ApiResponse<DisbursementDto>>> Create(
        [FromBody] CreateDisbursementRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var created = await _financeService.CreateDisbursementAsync(request, currentUser, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<DisbursementDto>.Ok(created, "Disbursement recorded."));
    }

    [HttpPatch("api/disbursements/{id}/status")]
    [Authorize(Roles = nameof(VaiTroHeThong.CanBoDuAn))]
    public async Task<ActionResult<ApiResponse<DisbursementDto>>> UpdateStatus(
        string id,
        [FromBody] UpdateDisbursementStatusRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var updated = await _financeService.UpdateDisbursementStatusAsync(id, request.TrangThaiDich, currentUser, cancellationToken);
        return Ok(ApiResponse<DisbursementDto>.Ok(updated, "Disbursement status updated."));
    }
}
