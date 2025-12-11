using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Services;
using StarterPackAPIV2.Services.Interfaces;

namespace StarterPackAPIV2.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class ApplicationMenusController : ControllerBase
{
    private readonly IApplicationMenuService _service;
    private readonly ICurrentUserService _currentUserService;

    public ApplicationMenusController(
        IApplicationMenuService service,
        ICurrentUserService userContextService)
    {
        _service = service;
        _currentUserService = userContextService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<ApplicationMenuDto>>>> GetAll([FromQuery] PagedRequest request)
    {
        var result = await _service.GetAllAsync(request);
        return Ok(ApiResponse<PagedResponse<ApplicationMenuDto>>.SuccessResponse(result));
    }

    [HttpGet("module/{moduleId}")]
    public async Task<ActionResult<ApiResponse<List<ApplicationMenuDto>>>> GetByModule(Guid moduleId)
    {
        var result = await _service.GetByModuleAsync(moduleId);
        return Ok(ApiResponse<List<ApplicationMenuDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ApplicationMenuDto>>> GetById(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result == null)
        {
            return NotFound(ApiResponse<ApplicationMenuDto>.ErrorResponse("Menu not found"));
        }

        return Ok(ApiResponse<ApplicationMenuDto>.SuccessResponse(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ApplicationMenuDto>>> Create([FromBody] CreateApplicationMenuRequest request)
    {
        if (await _service.CodeExistsAsync(request.Code))
        {
            return BadRequest(ApiResponse<ApplicationMenuDto>.ErrorResponse("Menu code already exists"));
        }

        var userId = _currentUserService.GetCurrentUserId();
        var result = await _service.CreateAsync(request, userId);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<ApplicationMenuDto>.SuccessResponse(result, "Menu created successfully"));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<ApplicationMenuDto>>> Update(Guid id, [FromBody] UpdateApplicationMenuRequest request)
    {
        if (await _service.CodeExistsAsync(request.Code, id))
        {
            return BadRequest(ApiResponse<ApplicationMenuDto>.ErrorResponse("Menu code already exists"));
        }

        var userId = _currentUserService.GetCurrentUserId();
        var result = await _service.UpdateAsync(id, request, userId);

        if (result == null)
        {
            return NotFound(ApiResponse<ApplicationMenuDto>.ErrorResponse("Menu not found"));
        }

        return Ok(ApiResponse<ApplicationMenuDto>.SuccessResponse(result, "Menu updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
    {
        var userId = _currentUserService.GetCurrentUserId();
        var result = await _service.DeleteAsync(id, userId);

        if (!result)
        {
            return NotFound(ApiResponse<object>.ErrorResponse("Menu not found"));
        }

        return Ok(ApiResponse<object?>.SuccessResponse(null, "Menu deleted successfully"));
    }
}
