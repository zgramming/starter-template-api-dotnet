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
public class MasterDataController : ControllerBase
{
    private readonly IMasterDataService _service;
    private readonly ICurrentUserService _currentUserService;

    public MasterDataController(
        IMasterDataService service,
        ICurrentUserService userContextService)
    {
        _service = service;
        _currentUserService = userContextService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<MasterDataDto>>>> GetAll([FromQuery] PagedRequest request)
    {
        var result = await _service.GetAllAsync(request);
        return Ok(ApiResponse<PagedResponse<MasterDataDto>>.SuccessResponse(result));
    }

    [HttpGet("category/{categoryId}")]
    public async Task<ActionResult<ApiResponse<List<MasterDataDto>>>> GetByCategory(Guid categoryId)
    {
        var result = await _service.GetByCategoryAsync(categoryId);
        return Ok(ApiResponse<List<MasterDataDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<MasterDataDto>>> GetById(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result == null)
        {
            return NotFound(ApiResponse<MasterDataDto>.ErrorResponse("Master data not found"));
        }

        return Ok(ApiResponse<MasterDataDto>.SuccessResponse(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<MasterDataDto>>> Create([FromBody] CreateMasterDataRequest request)
    {
        if (await _service.CodeExistsAsync(request.CategoryId, request.Code))
        {
            return BadRequest(ApiResponse<MasterDataDto>.ErrorResponse("Master data code already exists in this category"));
        }

        var userId = _currentUserService.GetCurrentUserId();
        var result = await _service.CreateAsync(request, userId);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<MasterDataDto>.SuccessResponse(result, "Master data created successfully"));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<MasterDataDto>>> Update(Guid id, [FromBody] UpdateMasterDataRequest request)
    {
        if (await _service.CodeExistsAsync(request.CategoryId, request.Code, id))
        {
            return BadRequest(ApiResponse<MasterDataDto>.ErrorResponse("Master data code already exists in this category"));
        }

        var userId = _currentUserService.GetCurrentUserId();
        var result = await _service.UpdateAsync(id, request, userId);

        if (result == null)
        {
            return NotFound(ApiResponse<MasterDataDto>.ErrorResponse("Master data not found"));
        }

        return Ok(ApiResponse<MasterDataDto>.SuccessResponse(result, "Master data updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
    {
        var userId = _currentUserService.GetCurrentUserId();
        var result = await _service.DeleteAsync(id, userId);

        if (!result)
        {
            return NotFound(ApiResponse<object>.ErrorResponse("Master data not found"));
        }

        return Ok(ApiResponse<object?>.SuccessResponse(null, "Master data deleted successfully"));
    }
}
