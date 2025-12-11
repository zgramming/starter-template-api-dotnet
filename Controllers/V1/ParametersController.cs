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
public class ParametersController : ControllerBase
{
    private readonly IParameterService _service;
    private readonly ICurrentUserService _currentUserService;

    public ParametersController(
        IParameterService service,
        ICurrentUserService userContextService)
    {
        _service = service;
        _currentUserService = userContextService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResponse<ParameterDto>>>> GetAll([FromQuery] PagedRequest request)
    {
        var result = await _service.GetAllAsync(request);
        return Ok(ApiResponse<PagedResponse<ParameterDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ParameterDto>>> GetById(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result == null)
        {
            return NotFound(ApiResponse<ParameterDto>.ErrorResponse("Parameter not found"));
        }

        return Ok(ApiResponse<ParameterDto>.SuccessResponse(result));
    }

    [HttpGet("code/{code}")]
    public async Task<ActionResult<ApiResponse<ParameterDto>>> GetByCode(string code)
    {
        var result = await _service.GetByCodeAsync(code);
        if (result == null)
        {
            return NotFound(ApiResponse<ParameterDto>.ErrorResponse("Parameter not found"));
        }

        return Ok(ApiResponse<ParameterDto>.SuccessResponse(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ParameterDto>>> Create([FromBody] CreateParameterRequest request)
    {
        if (await _service.CodeExistsAsync(request.Code))
        {
            return BadRequest(ApiResponse<ParameterDto>.ErrorResponse("Parameter code already exists"));
        }

        var userId = _currentUserService.GetCurrentUserId();
        var result = await _service.CreateAsync(request, userId);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<ParameterDto>.SuccessResponse(result, "Parameter created successfully"));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<ParameterDto>>> Update(Guid id, [FromBody] UpdateParameterRequest request)
    {
        if (await _service.CodeExistsAsync(request.Code, id))
        {
            return BadRequest(ApiResponse<ParameterDto>.ErrorResponse("Parameter code already exists"));
        }

        var userId = _currentUserService.GetCurrentUserId();
        var result = await _service.UpdateAsync(id, request, userId);

        if (result == null)
        {
            return NotFound(ApiResponse<ParameterDto>.ErrorResponse("Parameter not found"));
        }

        return Ok(ApiResponse<ParameterDto>.SuccessResponse(result, "Parameter updated successfully"));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
    {
        var userId = _currentUserService.GetCurrentUserId();
        var result = await _service.DeleteAsync(id, userId);

        if (!result)
        {
            return NotFound(ApiResponse<object>.ErrorResponse("Parameter not found"));
        }

        return Ok(ApiResponse<object?>.SuccessResponse(null, "Parameter deleted successfully"));
    }
}
