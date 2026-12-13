using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QldaApi.Application.Common;
using QldaApi.Application.Subsystems.HR;
using QldaApi.Domain.Enums;

namespace QldaApi.Presentation.Controllers;

[ApiController]
[Route("api/departments")]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly IHRService _hrService;

    public DepartmentsController(IHRService hrService)
    {
        _hrService = hrService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<DepartmentDto>>>> GetAll(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var items = await _hrService.GetDepartmentsAsync(search, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<DepartmentDto>>.Ok(items));
    }

    [HttpPost]
    [Authorize(Roles = nameof(VaiTroHeThong.LanhDao))]
    public async Task<ActionResult<ApiResponse<DepartmentDto>>> Create(
        [FromBody] CreateDepartmentRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _hrService.CreateDepartmentAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<DepartmentDto>.Ok(created, "Department created."));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.LanhDao))]
    public async Task<ActionResult<ApiResponse<DepartmentDto>>> Update(
        string id,
        [FromBody] UpdateDepartmentRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _hrService.UpdateDepartmentAsync(id, request, cancellationToken);
        return Ok(ApiResponse<DepartmentDto>.Ok(updated, "Department updated."));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.LanhDao))]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        string id,
        CancellationToken cancellationToken)
    {
        await _hrService.DeleteDepartmentAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "Department deleted."));
    }
}
