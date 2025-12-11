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
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;
    private readonly ICurrentUserService _currentUserService;

    public RolesController(
        IRoleService roleService,
        ICurrentUserService userContextService)
    {
        _roleService = roleService;
        _currentUserService = userContextService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<RoleDto>>>> GetAll([FromQuery] PagedRequest request)
    {
        var result = await _roleService.GetAllAsync(request);
        return Ok(ApiResponse<PagedResponse<RoleDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<RoleDto>>> GetById(Guid id)
    {
        var result = await _roleService.GetByIdAsync(id);
        if (result == null)
        {
            return NotFound(ApiResponse<RoleDto>.ErrorResponse("Role not found"));
        }

        return Ok(ApiResponse<RoleDto>.SuccessResponse(result));
    }

    [HttpGet("code/{code}")]
    public async Task<ActionResult<ApiResponse<RoleDto>>> GetByCode(string code)
    {
        var result = await _roleService.GetByCodeAsync(code);
        if (result == null)
        {
            return NotFound(ApiResponse<RoleDto>.ErrorResponse("Role not found"));
        }

        return Ok(ApiResponse<RoleDto>.SuccessResponse(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<RoleDto>>> Create([FromBody] CreateRoleRequest request)
    {
        // Validate code uniqueness
        if (await _roleService.CodeExistsAsync(request.Code))
        {
            return BadRequest(ApiResponse<RoleDto>.ErrorResponse("Role code already exists"));
        }

        var userId = _currentUserService.GetCurrentUserId();
        var result = await _roleService.CreateAsync(request, userId);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<RoleDto>.SuccessResponse(result, "Role created successfully"));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<RoleDto>>> Update(Guid id, [FromBody] UpdateRoleRequest request)
    {
        // Validate code uniqueness
        if (await _roleService.CodeExistsAsync(request.Code, id))
        {
            return BadRequest(ApiResponse<RoleDto>.ErrorResponse("Role code already exists"));
        }

        var userId = _currentUserService.GetCurrentUserId();
        var result = await _roleService.UpdateAsync(id, request, userId);

        if (result == null)
        {
            return NotFound(ApiResponse<RoleDto>.ErrorResponse("Role not found"));
        }

        return Ok(ApiResponse<RoleDto>.SuccessResponse(result, "Role updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
    {
        var userId = _currentUserService.GetCurrentUserId();
        var result = await _roleService.DeleteAsync(id, userId);

        if (!result)
        {
            return NotFound(ApiResponse<object>.ErrorResponse("Role not found"));
        }

        return Ok(ApiResponse<object?>.SuccessResponse(null, "Role deleted successfully"));
    }
}
