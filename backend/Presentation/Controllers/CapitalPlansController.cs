using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QldaApi.Application.Common;
using QldaApi.Application.Subsystems.Finance;
using QldaApi.Domain.Enums;

namespace QldaApi.Presentation.Controllers;

[ApiController]
[Authorize(Roles = $"{nameof(VaiTroHeThong.LanhDao)},{nameof(VaiTroHeThong.TruongPhong)},{nameof(VaiTroHeThong.CanBoDuAn)}")]
public class CapitalPlansController : ControllerBase
{
    private readonly IFinanceService _financeService;

    public CapitalPlansController(IFinanceService financeService)
    {
        _financeService = financeService;
    }

    [HttpGet("api/capital-plans")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CapitalPlanDto>>>> GetAll(
        [FromQuery] string? maDuAn,
        [FromQuery] int? nam,
        [FromQuery] TrangThaiKHV? trangThai,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var items = await _financeService.GetCapitalPlansAsync(currentUser, maDuAn, nam, trangThai, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<CapitalPlanDto>>.Ok(items));
    }

    [HttpGet("api/projects/{duAnId}/capital-plans")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CapitalPlanDto>>>> GetByProject(
        string duAnId,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var items = await _financeService.GetCapitalPlansAsync(currentUser, duAnId, null, null, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<CapitalPlanDto>>.Ok(items));
    }

    [HttpPost("api/capital-plans")]
    [Authorize(Roles = nameof(VaiTroHeThong.TruongPhong))]
    public async Task<ActionResult<ApiResponse<CapitalPlanDto>>> Create(
        [FromBody] CreateCapitalPlanRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var created = await _financeService.CreateCapitalPlanAsync(request, currentUser, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<CapitalPlanDto>.Ok(created, "Capital plan created."));
    }

    [HttpPut("api/capital-plans/{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.TruongPhong))]
    public async Task<ActionResult<ApiResponse<CapitalPlanDto>>> Update(
        string id,
        [FromBody] UpdateCapitalPlanRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var updated = await _financeService.UpdateCapitalPlanAsync(id, request, currentUser, cancellationToken);
        return Ok(ApiResponse<CapitalPlanDto>.Ok(updated, "Capital plan updated."));
    }

    [HttpPatch("api/capital-plans/{id}/status")]
    [Authorize(Roles = $"{nameof(VaiTroHeThong.TruongPhong)},{nameof(VaiTroHeThong.LanhDao)}")]
    public async Task<ActionResult<ApiResponse<CapitalPlanDto>>> UpdateStatus(
        string id,
        [FromBody] UpdateCapitalPlanStatusRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var updated = await _financeService.UpdateCapitalPlanStatusAsync(id, request.TrangThaiDich, currentUser, cancellationToken);
        return Ok(ApiResponse<CapitalPlanDto>.Ok(updated, "Capital plan status updated."));
    }
}
