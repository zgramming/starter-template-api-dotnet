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
public class ApplicationModulesController : ControllerBase
{
    private readonly IApplicationModuleService _service;
    private readonly ICurrentUserService _currentUserService;

    public ApplicationModulesController(
        IApplicationModuleService service,
        ICurrentUserService currentUserService)
    {
        _service = service;
        _currentUserService = currentUserService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<ApplicationModuleDto>>>> GetAll([FromQuery] PagedRequest request)
    {
        var result = await _service.GetAllAsync(request);
        return Ok(ApiResponse<PagedResponse<ApplicationModuleDto>>.SuccessResponse(result));
    }

    [HttpGet("category/{categoryId}")]
    public async Task<ActionResult<ApiResponse<List<ApplicationModuleDto>>>> GetByCategory(Guid categoryId)
    {
        var result = await _service.GetByCategoryAsync(categoryId);
        return Ok(ApiResponse<List<ApplicationModuleDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ApplicationModuleDto>>> GetById(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result == null)
        {
            return NotFound(ApiResponse<ApplicationModuleDto>.ErrorResponse("Module not found"));
        }

        return Ok(ApiResponse<ApplicationModuleDto>.SuccessResponse(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ApplicationModuleDto>>> Create([FromBody] CreateApplicationModuleRequest request)
    {
        if (await _service.CodeExistsAsync(request.Code))
        {
            return BadRequest(ApiResponse<ApplicationModuleDto>.ErrorResponse("Module code already exists"));
        }

        var userId = _currentUserService.GetCurrentUserId();
        var result = await _service.CreateAsync(request, userId);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<ApplicationModuleDto>.SuccessResponse(result, "Module created successfully"));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<ApplicationModuleDto>>> Update(Guid id, [FromBody] UpdateApplicationModuleRequest request)
    {
        if (await _service.CodeExistsAsync(request.Code, id))
        {
            return BadRequest(ApiResponse<ApplicationModuleDto>.ErrorResponse("Module code already exists"));
        }

        var userId = _currentUserService.GetCurrentUserId();
        var result = await _service.UpdateAsync(id, request, userId);

        if (result == null)
        {
            return NotFound(ApiResponse<ApplicationModuleDto>.ErrorResponse("Module not found"));
        }

        return Ok(ApiResponse<ApplicationModuleDto>.SuccessResponse(result, "Module updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
    {
        var userId = _currentUserService.GetCurrentUserId();
        var result = await _service.DeleteAsync(id, userId);

        if (!result)
        {
            return NotFound(ApiResponse<object>.ErrorResponse("Module not found"));
        }

        return Ok(ApiResponse<object?>.SuccessResponse(null, "Module deleted successfully"));
    }
}
