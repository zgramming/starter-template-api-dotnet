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
public class MasterCategoriesController : ControllerBase
{
    private readonly IMasterCategoryService _service;
    private readonly ICurrentUserService _currentUserService;

    public MasterCategoriesController(
        IMasterCategoryService service,
        ICurrentUserService userContextService)
    {
        _service = service;
        _currentUserService = userContextService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<MasterCategoryDto>>>> GetAll([FromQuery] PagedRequest request)
    {
        var result = await _service.GetAllAsync(request);
        return Ok(ApiResponse<PagedResponse<MasterCategoryDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<MasterCategoryDto>>> GetById(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result == null)
        {
            return NotFound(ApiResponse<MasterCategoryDto>.ErrorResponse("Master category not found"));
        }

        return Ok(ApiResponse<MasterCategoryDto>.SuccessResponse(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<MasterCategoryDto>>> Create([FromBody] CreateMasterCategoryRequest request)
    {
        if (await _service.CodeExistsAsync(request.Code))
        {
            return BadRequest(ApiResponse<MasterCategoryDto>.ErrorResponse("Master category code already exists"));
        }

        var userId = _currentUserService.GetCurrentUserId();
        var result = await _service.CreateAsync(request, userId);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<MasterCategoryDto>.SuccessResponse(result, "Master category created successfully"));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<MasterCategoryDto>>> Update(Guid id, [FromBody] UpdateMasterCategoryRequest request)
    {
        if (await _service.CodeExistsAsync(request.Code, id))
        {
            return BadRequest(ApiResponse<MasterCategoryDto>.ErrorResponse("Master category code already exists"));
        }

        var userId = _currentUserService.GetCurrentUserId();
        var result = await _service.UpdateAsync(id, request, userId);

        if (result == null)
        {
            return NotFound(ApiResponse<MasterCategoryDto>.ErrorResponse("Master category not found"));
        }

        return Ok(ApiResponse<MasterCategoryDto>.SuccessResponse(result, "Master category updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
    {
        var userId = _currentUserService.GetCurrentUserId();
        var result = await _service.DeleteAsync(id, userId);

        if (!result)
        {
            return NotFound(ApiResponse<object>.ErrorResponse("Master category not found"));
        }

        return Ok(ApiResponse<object?>.SuccessResponse(null, "Master category deleted successfully"));
    }
}
