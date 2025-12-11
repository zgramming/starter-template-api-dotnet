using StarterPackAPIV2.Extensions.Mappings;
using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Models.Common;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;
using StarterPackAPIV2.Services.Interfaces;

namespace StarterPackAPIV2.Services;

public class ParameterService(IParameterRepository repository) : IParameterService
{
    private readonly IParameterRepository _repository = repository;

    public async Task<PagedResponse<ParameterDto>> GetAllAsync(PagedRequest request)
    {
        var result = await _repository.GetPagedAsync(
            pageNumber: request.PageNumber,
            pageSize: request.PageSize,
            filter: p => p.Status,
            orderBy: request.SortBy switch
            {
                "code" => q => request.SortDescending ? q.OrderByDescending(p => p.Code) : q.OrderBy(p => p.Code),
                "name" => q => request.SortDescending ? q.OrderByDescending(p => p.Name) : q.OrderBy(p => p.Name),
                _ => q => q.OrderBy(p => p.Name)
            }
        );

        var dtos = result.Items.ToDto();

        return new PagedResponse<ParameterDto>
        {
            Data = dtos,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalRecords = result.TotalCount,
            TotalPages = result.TotalPages
        };
    }

    public async Task<ParameterDto?> GetByIdAsync(Guid id)
    {
        var parameter = await _repository.GetByIdAsync(id);
        return parameter?.ToDto();
    }

    public async Task<ParameterDto?> GetByCodeAsync(string code)
    {
        var parameter = await _repository.GetByCodeAsync(code);
        return parameter?.ToDto();
    }

    public async Task<ParameterDto> CreateAsync(CreateParameterRequest request, Guid? createdBy)
    {
        var parameter = request.ToEntity(createdBy);

        await _repository.AddAsync(parameter);

        return parameter.ToDto();
    }

    public async Task<ParameterDto?> UpdateAsync(Guid id, UpdateParameterRequest request, Guid? updatedBy)
    {
        var parameter = await _repository.GetByIdAsync(id);
        if (parameter == null) return null;

        parameter.UpdateFromRequest(request, updatedBy);

        await _repository.UpdateAsync(parameter);

        return parameter.ToDto();
    }

    public async Task<bool> DeleteAsync(Guid id, Guid? deletedBy)
    {
        var parameter = await _repository.GetByIdAsync(id);
        if (parameter == null) return false;

        parameter.UpdatedBy = deletedBy;
        await _repository.DeleteAsync(id);

        return true;
    }

    public async Task<bool> DeleteRangeAsync(List<Guid> ids, Guid? deletedBy)
    {
        if (ids == null || !ids.Any()) return false;

        await _repository.DeleteRangeAsync(ids);
        return true;
    }

    public async Task<bool> CodeExistsAsync(string code, Guid? excludeId = null)
    {
        return await _repository.CodeExistsAsync(code, excludeId);
    }
}
