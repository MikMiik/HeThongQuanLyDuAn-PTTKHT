using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QldaApi.Application.Common;
using QldaApi.Application.Subsystems.Construction;
using QldaApi.Domain.Enums;

namespace QldaApi.Presentation.Controllers;

[ApiController]
[Route("api/work-items/{hmId}/logs")]
[Authorize(Roles = $"{nameof(VaiTroHeThong.LanhDao)},{nameof(VaiTroHeThong.TruongPhong)},{nameof(VaiTroHeThong.CanBoDuAn)},{nameof(VaiTroHeThong.ThanhVien)}")]
public class DailyLogsController : ControllerBase
{
    private readonly IConstructionService _constructionService;

    public DailyLogsController(IConstructionService constructionService)
    {
        _constructionService = constructionService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<DailyLogDto>>>> GetByWorkItem(
        string hmId,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var items = await _constructionService.GetDailyLogsAsync(hmId, currentUser, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<DailyLogDto>>.Ok(items));
    }

    [HttpPost]
    [Authorize(Roles = nameof(VaiTroHeThong.ThanhVien))]
    public async Task<ActionResult<ApiResponse<DailyLogDto>>> Create(
        string hmId,
        [FromBody] CreateDailyLogRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var created = await _constructionService.CreateDailyLogAsync(hmId, request, currentUser, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<DailyLogDto>.Ok(created, "Daily log created."));
    }
}
