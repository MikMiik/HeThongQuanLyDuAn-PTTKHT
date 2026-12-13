using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QldaApi.Application.Common;
using QldaApi.Application.Subsystems.HR;
using QldaApi.Domain.Enums;

namespace QldaApi.Presentation.Controllers;

[ApiController]
[Authorize]
public class AssignmentsController : ControllerBase
{
    private readonly IHRService _hrService;

    public AssignmentsController(IHRService hrService)
    {
        _hrService = hrService;
    }

    [HttpGet("api/projects/{duAnId}/assignments")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<AssignmentDto>>>> GetByProject(
        string duAnId,
        CancellationToken cancellationToken)
    {
        var items = await _hrService.GetProjectAssignmentsAsync(duAnId, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<AssignmentDto>>.Ok(items));
    }

    [HttpPost("api/assignments")]
    [Authorize(Roles = nameof(VaiTroHeThong.LanhDao))]
    public async Task<ActionResult<ApiResponse<AssignmentDto>>> Create(
        [FromBody] CreateAssignmentRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _hrService.CreateAssignmentAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<AssignmentDto>.Ok(created, "Assignment created."));
    }

    [HttpDelete("api/assignments/{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.LanhDao))]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        string id,
        CancellationToken cancellationToken)
    {
        await _hrService.DeleteAssignmentAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "Assignment deleted."));
    }
}
