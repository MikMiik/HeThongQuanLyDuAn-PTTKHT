using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QldaApi.Application.Common;
using QldaApi.Application.Subsystems.HR;
using QldaApi.Domain.Enums;

namespace QldaApi.Presentation.Controllers;

[ApiController]
[Route("api/members")]
[Authorize]
public class MembersController : ControllerBase
{
    private readonly IHRService _hrService;

    public MembersController(IHRService hrService)
    {
        _hrService = hrService;
    }

    [HttpGet]
    [Authorize(Roles = $"{nameof(VaiTroHeThong.Admin)},{nameof(VaiTroHeThong.LanhDao)},{nameof(VaiTroHeThong.TruongPhong)}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<MemberDto>>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? maPhongBan,
        [FromQuery] bool? chuaCoTaiKhoan,
        CancellationToken cancellationToken)
    {
        var items = await _hrService.GetMembersAsync(search, maPhongBan, chuaCoTaiKhoan, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<MemberDto>>.Ok(items));
    }

    [HttpPost]
    [Authorize(Roles = nameof(VaiTroHeThong.LanhDao))]
    public async Task<ActionResult<ApiResponse<MemberDto>>> Create(
        [FromBody] CreateMemberRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _hrService.CreateMemberAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<MemberDto>.Ok(created, "Member created."));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.LanhDao))]
    public async Task<ActionResult<ApiResponse<MemberDto>>> Update(
        string id,
        [FromBody] UpdateMemberRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _hrService.UpdateMemberAsync(id, request, cancellationToken);
        return Ok(ApiResponse<MemberDto>.Ok(updated, "Member updated."));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.LanhDao))]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        string id,
        CancellationToken cancellationToken)
    {
        await _hrService.DeleteMemberAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "Member deleted."));
    }
}
