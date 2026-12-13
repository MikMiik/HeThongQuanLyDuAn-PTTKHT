using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QldaApi.Application.Common;
using QldaApi.Application.Subsystems.Construction;
using QldaApi.Domain.Enums;

namespace QldaApi.Presentation.Controllers;

[ApiController]
[Authorize(Roles = $"{nameof(VaiTroHeThong.LanhDao)},{nameof(VaiTroHeThong.TruongPhong)},{nameof(VaiTroHeThong.CanBoDuAn)},{nameof(VaiTroHeThong.ThanhVien)}")]
public class WorkItemsController : ControllerBase
{
    private readonly IConstructionService _constructionService;

    public WorkItemsController(IConstructionService constructionService)
    {
        _constructionService = constructionService;
    }

    [HttpGet("api/contracts/{hdId}/work-items")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<WorkItemDto>>>> GetByContract(
        string hdId,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var items = await _constructionService.GetWorkItemsByContractAsync(hdId, currentUser, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<WorkItemDto>>.Ok(items));
    }

    [HttpPost("api/contracts/{hdId}/work-items")]
    [Authorize(Roles = nameof(VaiTroHeThong.CanBoDuAn))]
    public async Task<ActionResult<ApiResponse<WorkItemDto>>> Create(
        string hdId,
        [FromBody] WorkItemRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var created = await _constructionService.CreateWorkItemAsync(hdId, request, currentUser, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<WorkItemDto>.Ok(created, "Work item created."));
    }

    [HttpPut("api/contracts/{hdId}/work-items/{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.CanBoDuAn))]
    public async Task<ActionResult<ApiResponse<WorkItemDto>>> Update(
        string hdId,
        string id,
        [FromBody] WorkItemRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var updated = await _constructionService.UpdateWorkItemAsync(hdId, id, request, currentUser, cancellationToken);
        return Ok(ApiResponse<WorkItemDto>.Ok(updated, "Work item updated."));
    }

    [HttpDelete("api/contracts/{hdId}/work-items/{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.CanBoDuAn))]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        string hdId,
        string id,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        await _constructionService.DeleteWorkItemAsync(hdId, id, currentUser, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "Work item deleted."));
    }

    [HttpPatch("api/work-items/{hmId}/status")]
    [Authorize(Roles = nameof(VaiTroHeThong.ThanhVien))]
    public async Task<ActionResult<ApiResponse<WorkItemDto>>> UpdateStatus(
        string hmId,
        [FromBody] UpdateWorkItemStatusRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var updated = await _constructionService.UpdateWorkItemStatusAsync(hmId, request.TrangThai, currentUser, cancellationToken);
        return Ok(ApiResponse<WorkItemDto>.Ok(updated, "Work item status updated."));
    }
}
