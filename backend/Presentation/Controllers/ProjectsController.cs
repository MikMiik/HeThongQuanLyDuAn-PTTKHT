using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QldaApi.Application.Common;
using QldaApi.Application.Subsystems.Project;
using QldaApi.Domain.Enums;

namespace QldaApi.Presentation.Controllers;

[ApiController]
[Route("api/projects")]
[Authorize(Roles = $"{nameof(VaiTroHeThong.LanhDao)},{nameof(VaiTroHeThong.TruongPhong)},{nameof(VaiTroHeThong.CanBoDuAn)},{nameof(VaiTroHeThong.ThanhVien)}")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ProjectListItemDto>>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? maChuDauTu,
        [FromQuery] int? nam,
        [FromQuery] TrangThaiDuAn? trangThai,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var items = await _projectService.GetProjectsAsync(currentUser, search, maChuDauTu, nam, trangThai, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<ProjectListItemDto>>.Ok(items));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ProjectDetailDto>>> GetById(
        string id,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var detail = await _projectService.GetProjectByIdAsync(id, currentUser, cancellationToken);
        return Ok(ApiResponse<ProjectDetailDto>.Ok(detail));
    }

    [HttpPost]
    [Authorize(Roles = nameof(VaiTroHeThong.TruongPhong))]
    public async Task<ActionResult<ApiResponse<ProjectDetailDto>>> Create(
        [FromBody] CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var created = await _projectService.CreateProjectAsync(request, currentUser, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<ProjectDetailDto>.Ok(created, "Project created."));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.TruongPhong))]
    public async Task<ActionResult<ApiResponse<ProjectDetailDto>>> Update(
        string id,
        [FromBody] UpdateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var updated = await _projectService.UpdateProjectAsync(id, request, currentUser, cancellationToken);
        return Ok(ApiResponse<ProjectDetailDto>.Ok(updated, "Project updated."));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.TruongPhong))]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        string id,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        await _projectService.DeleteProjectAsync(id, currentUser, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "Project deleted."));
    }

    [HttpPost("{id}/transition")]
    [Authorize(Roles = $"{nameof(VaiTroHeThong.TruongPhong)},{nameof(VaiTroHeThong.LanhDao)}")]
    public async Task<ActionResult<ApiResponse<ProjectDetailDto>>> Transition(
        string id,
        [FromBody] TransitionProjectRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var updated = await _projectService.TransitionStatusAsync(id, request.TrangThaiDich, currentUser, cancellationToken);
        return Ok(ApiResponse<ProjectDetailDto>.Ok(updated, "Project status updated."));
    }
}
