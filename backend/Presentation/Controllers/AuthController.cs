using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QldaApi.Application.Common;
using QldaApi.Application.Subsystems.AccountAuth;

namespace QldaApi.Presentation.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(request, cancellationToken);
        return Ok(ApiResponse<LoginResponseDto>.Ok(result, "Login successful."));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<AuthUserDto>>> Me(CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var result = await _authService.GetCurrentUserAsync(currentUser.MaTaiKhoan, cancellationToken);
        return Ok(ApiResponse<AuthUserDto>.Ok(result));
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        await _authService.ChangePasswordAsync(currentUser.MaTaiKhoan, request, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "Password changed successfully."));
    }

    [HttpPost("logout")]
    [Authorize]
    public ActionResult<ApiResponse<object>> Logout()
    {
        return Ok(ApiResponse<object>.Ok(null, "Logged out."));
    }
}
