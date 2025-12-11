using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Services.Interfaces;

namespace StarterPackAPIV2.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class AccessControlController(
    IAccessControlService accessControlService,
    ICurrentUserService currentUserService) : ControllerBase
{
    private readonly IAccessControlService _accessControlService = accessControlService;
    private readonly ICurrentUserService _currentUserService = currentUserService;

    // Get user's menu structure with permissions
    [HttpGet("my-menu-structure")]
    public async Task<ActionResult<ApiResponse<UserMenuStructureDto>>> GetMyMenuStructure()
    {
        var userId = _currentUserService.GetCurrentUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var menuStructure = await _accessControlService.GetUserMenuStructureAsync(userId.Value);
        return Ok(ApiResponse<UserMenuStructureDto>.SuccessResponse(menuStructure));
    }

    // Grant category access to user
    [HttpPost("categories")]
    public async Task<ActionResult<ApiResponse<AccessCategoryDto>>> GrantCategoryAccess([FromBody] GrantCategoryAccessRequest request)
    {
        var createdBy = _currentUserService.GetCurrentUserId();
        await _accessControlService.GrantCategoryAccessAsync(request.UserId, request.CategoryId, createdBy);
        return Ok(ApiResponse<AccessCategoryDto?>.SuccessResponse(null, "Category access granted"));
    }

    // Grant module access to user
    [HttpPost("modules")]
    public async Task<ActionResult<ApiResponse<AccessModuleDto>>> GrantModuleAccess([FromBody] GrantModuleAccessRequest request)
    {
        var createdBy = _currentUserService.GetCurrentUserId();
        await _accessControlService.GrantModuleAccessAsync(request.UserId, request.ModuleId, createdBy);
        return Ok(ApiResponse<AccessModuleDto?>.SuccessResponse(null, "Module access granted"));
    }

    // Grant menu access with permissions
    [HttpPost("menus")]
    public async Task<ActionResult<ApiResponse<AccessMenuDto>>> GrantMenuAccess([FromBody] GrantMenuAccessRequest request)
    {
        var createdBy = _currentUserService.GetCurrentUserId();
        await _accessControlService.GrantMenuAccessAsync(request.UserId, request.MenuId, request.PermissionCodes, createdBy);
        return Ok(ApiResponse<AccessMenuDto?>.SuccessResponse(null, "Menu access granted"));
    }

    // Get user's all access summary
    [HttpGet("users/{userId}/summary")]
    public async Task<ActionResult<ApiResponse<UserAccessSummaryDto>>> GetUserAccessSummary(Guid userId)
    {
        var summary = await _accessControlService.GetUserAccessSummaryAsync(userId);

        if (summary == null)
        {
            return NotFound(ApiResponse<UserAccessSummaryDto>.ErrorResponse("User not found"));
        }

        return Ok(ApiResponse<UserAccessSummaryDto>.SuccessResponse(summary));
    }

    // Get user's access detail for specific menu
    [HttpGet("users/{userId}/menus/{menuId}/access")]
    public async Task<ActionResult<ApiResponse<UserMenuAccessDetailDto>>> GetUserMenuAccess(Guid userId, Guid menuId)
    {
        var result = await _accessControlService.GetUserMenuAccessDetailAsync(userId, menuId);

        if (result == null)
        {
            return NotFound(ApiResponse<UserMenuAccessDetailDto>.ErrorResponse("User or menu not found"));
        }

        return Ok(ApiResponse<UserMenuAccessDetailDto>.SuccessResponse(result));
    }
}
