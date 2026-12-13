using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QldaApi.Application.Common;
using QldaApi.Application.Subsystems.Construction;
using QldaApi.Domain.Enums;

namespace QldaApi.Presentation.Controllers;

[ApiController]
[Authorize(Roles = $"{nameof(VaiTroHeThong.LanhDao)},{nameof(VaiTroHeThong.TruongPhong)},{nameof(VaiTroHeThong.CanBoDuAn)},{nameof(VaiTroHeThong.ThanhVien)}")]
public class AcceptancesController : ControllerBase
{
    private readonly IConstructionService _constructionService;

    public AcceptancesController(IConstructionService constructionService)
    {
        _constructionService = constructionService;
    }

    [HttpGet("api/work-items/{hmId}/acceptances")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<AcceptanceDto>>>> GetByWorkItem(
        string hmId,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var items = await _constructionService.GetAcceptancesAsync(hmId, currentUser, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<AcceptanceDto>>.Ok(items));
    }

    [HttpPost("api/work-items/{hmId}/acceptances")]
    [Authorize(Roles = nameof(VaiTroHeThong.CanBoDuAn))]
    public async Task<ActionResult<ApiResponse<AcceptanceDto>>> Create(
        string hmId,
        [FromBody] AcceptanceRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var created = await _constructionService.CreateAcceptanceAsync(hmId, request, currentUser, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<AcceptanceDto>.Ok(created, "Acceptance recorded."));
    }

    [HttpPut("api/acceptances/{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.CanBoDuAn))]
    public async Task<ActionResult<ApiResponse<AcceptanceDto>>> Update(
        string id,
        [FromBody] AcceptanceRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var updated = await _constructionService.UpdateAcceptanceAsync(id, request, currentUser, cancellationToken);
        return Ok(ApiResponse<AcceptanceDto>.Ok(updated, "Acceptance updated."));
    }

    [HttpDelete("api/acceptances/{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.CanBoDuAn))]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        string id,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        await _constructionService.DeleteAcceptanceAsync(id, currentUser, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "Acceptance deleted."));
    }
}
