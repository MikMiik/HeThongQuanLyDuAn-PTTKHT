using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QldaApi.Application.Common;
using QldaApi.Application.Subsystems.AccountAuth;
using QldaApi.Domain.Enums;

namespace QldaApi.Presentation.Controllers;

[ApiController]
[Route("api/accounts")]
[Authorize(Roles = nameof(VaiTroHeThong.Admin))]
public class AccountsController : ControllerBase
{
    private readonly IAuthService _authService;

    public AccountsController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<AccountItemDto>>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] VaiTroHeThong? vaiTro,
        [FromQuery] bool? trangThai,
        CancellationToken cancellationToken)
    {
        var items = await _authService.GetAccountsAsync(search, vaiTro, trangThai, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<AccountItemDto>>.Ok(items));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<AccountItemDto>>> Create(
        [FromBody] CreateAccountRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _authService.CreateAccountAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<AccountItemDto>.Ok(created, "Account created."));
    }

    [HttpPut("{id}/role")]
    public async Task<ActionResult<ApiResponse<AccountItemDto>>> AssignRole(
        string id,
        [FromBody] UpdateAccountRoleRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var updated = await _authService.AssignRoleAsync(id, request.VaiTroHeThong, currentUser.MaTaiKhoan, cancellationToken);
        return Ok(ApiResponse<AccountItemDto>.Ok(updated, "Role updated."));
    }

    [HttpPatch("{id}/lock")]
    public async Task<ActionResult<ApiResponse<AccountItemDto>>> SetLockStatus(
        string id,
        [FromBody] SetAccountLockRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var updated = await _authService.SetLockStatusAsync(id, request.Locked, currentUser.MaTaiKhoan, cancellationToken);
        var message = request.Locked ? "Account locked." : "Account unlocked.";
        return Ok(ApiResponse<AccountItemDto>.Ok(updated, message));
    }

    [HttpPost("{id}/reset-password")]
    public async Task<ActionResult<ApiResponse<object>>> ResetPassword(
        string id,
        [FromBody] ResetPasswordRequest request,
        CancellationToken cancellationToken)
    {
        await _authService.ResetPasswordAsync(id, request.MatKhauMoi, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "Password reset successfully."));
    }
}
