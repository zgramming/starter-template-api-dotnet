using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StarterPackAPIV2.Constants;
using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Services.Interfaces;

namespace StarterPackAPIV2.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ICurrentUserService _currentUserService;

    public UsersController(
        IUserService userService,
        ICurrentUserService currentUserService)
    {
        _userService = userService;
        _currentUserService = currentUserService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<UserDto>>> GetUsers([FromQuery] PagedRequest request)
    {
        var result = await _userService.GetAllAsync(request);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetUser(Guid id)
    {
        var user = await _userService.GetByIdAsync(id);

        if (user == null)
        {
            return NotFound(ApiResponse<UserDto>.ErrorResponse("User not found"));
        }

        return Ok(ApiResponse<UserDto>.SuccessResponse(user));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<UserDto>>> CreateUser([FromBody] CreateUserRequest request)
    {
        // Validate unique constraints
        if (await _userService.UsernameExistsAsync(request.Username))
        {
            return BadRequest(ApiResponse<UserDto>.ErrorResponse("Username already exists"));
        }

        if (await _userService.EmailExistsAsync(request.Email))
        {
            return BadRequest(ApiResponse<UserDto>.ErrorResponse("Email already exists"));
        }

        var createdBy = _currentUserService.GetCurrentUserId();
        var user = await _userService.CreateAsync(request, createdBy);

        return CreatedAtAction(nameof(GetUser), new { id = user.Id },
            ApiResponse<UserDto>.SuccessResponse(user, "User created successfully"));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> UpdateUser(Guid id, [FromBody] UpdateUserRequest request)
    {
        // Validate unique constraints
        if (await _userService.EmailExistsAsync(request.Email, id))
        {
            return BadRequest(ApiResponse<UserDto>.ErrorResponse("Email already exists"));
        }

        var updatedBy = _currentUserService.GetCurrentUserId();
        var user = await _userService.UpdateAsync(id, request, updatedBy);

        if (user == null)
        {
            return NotFound(ApiResponse<UserDto>.ErrorResponse("User not found"));
        }

        return Ok(ApiResponse<UserDto>.SuccessResponse(user, "User updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteUser(Guid id)
    {
        var deletedBy = _currentUserService.GetCurrentUserId();
        var deleted = await _userService.DeleteAsync(id, deletedBy);

        if (!deleted)
        {
            return NotFound(ApiResponse<object>.ErrorResponse("User not found"));
        }

        return Ok(ApiResponse<object>.SuccessResponse(null, "User deleted successfully"));
    }

    [HttpPost("{id}/change-password")]
    public async Task<ActionResult<ApiResponse<object>>> ChangePassword(Guid id, [FromBody] ChangePasswordRequest request)
    {
        var currentUserId = _currentUserService.GetCurrentUserId();

        // Users can only change their own password unless they're admin
        if (currentUserId != id)
        {
            var currentUserRole = _currentUserService.GetCurrentUserRole();
            if (currentUserRole != RoleCodes.SuperAdmin && currentUserRole != RoleCodes.Admin)
            {
                return Forbid();
            }
        }

        if (request.NewPassword != request.ConfirmPassword)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse("Passwords do not match"));
        }

        // Note: Password verification should be added to UserService
        // For now, using the service's ChangePasswordAsync method
        var changed = await _userService.ChangePasswordAsync(id, request.NewPassword, currentUserId);

        if (!changed)
        {
            return NotFound(ApiResponse<object>.ErrorResponse("User not found"));
        }

        return Ok(ApiResponse<object>.SuccessResponse(null, "Password changed successfully"));
    }
}
