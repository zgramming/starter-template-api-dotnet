using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Services.Interfaces;

namespace StarterPackAPIV2.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ICurrentUserService _currentUserService;

    public AuthController(
        IAuthService authService,
        ICurrentUserService userContextService)
    {
        _authService = authService;
        _currentUserService = userContextService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);

        if (result == null)
        {
            return Unauthorized(ApiResponse<LoginResponse>.ErrorResponse("Invalid username or password"));
        }

        return Ok(ApiResponse<LoginResponse>.SuccessResponse(result, "Login successful"));
    }

    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var result = await _authService.RefreshTokenAsync(request.RefreshToken);

        if (result == null)
        {
            return Unauthorized(ApiResponse<LoginResponse>.ErrorResponse("Invalid or expired refresh token"));
        }

        return Ok(ApiResponse<LoginResponse>.SuccessResponse(result, "Token refreshed successfully"));
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> Logout()
    {
        var userId = _currentUserService.GetCurrentUserId();

        if (userId == null)
        {
            return Unauthorized(ApiResponse<object>.ErrorResponse("Invalid user session"));
        }

        await _authService.LogoutAsync(userId.Value);

        return Ok(ApiResponse<object>.SuccessResponse(null, "Logout successful"));
    }

    [HttpPost("revoke-token")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> RevokeToken([FromBody] RefreshTokenRequest request)
    {
        var result = await _authService.RevokeTokenAsync(request.RefreshToken);

        if (!result)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse("Failed to revoke token"));
        }

        return Ok(ApiResponse<object>.SuccessResponse(null, "Token revoked successfully"));
    }

    [HttpGet("me")]
    [Authorize]
    public ActionResult<ApiResponse<object>> GetCurrentUser()
    {
        var userId = _currentUserService.GetCurrentUserId();
        var username = _currentUserService.GetCurrentUsername();
        var role = _currentUserService.GetCurrentUserRole();

        var userInfo = new
        {
            UserId = userId,
            Username = username,
            Role = role
        };

        return Ok(ApiResponse<object>.SuccessResponse(userInfo, "User information retrieved"));
    }
}
