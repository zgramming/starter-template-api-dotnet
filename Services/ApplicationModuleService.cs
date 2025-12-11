using StarterPackAPIV2.Extensions.Mappings;
using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Models.Common;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;
using StarterPackAPIV2.Services.Interfaces;

namespace StarterPackAPIV2.Services;

public class ApplicationModuleService(IApplicationModuleRepository repository) : IApplicationModuleService
{
    private readonly IApplicationModuleRepository _repository = repository;

    public async Task<PagedResponse<ApplicationModuleDto>> GetAllAsync(PagedRequest request)
    {
        var result = await _repository.GetPagedAsync(
            pageNumber: request.PageNumber,
            pageSize: request.PageSize,
            filter: m => m.Status,
            orderBy: request.SortBy switch
            {
                "code" => q => request.SortDescending ? q.OrderByDescending(m => m.Code) : q.OrderBy(m => m.Code),
                "name" => q => request.SortDescending ? q.OrderByDescending(m => m.Name) : q.OrderBy(m => m.Name),
                _ => q => q.OrderBy(m => m.OrderIndex).ThenBy(m => m.Name)
            },
            m => m.Category // Include Category for projection
        );

        var dtos = result.Items.Select(m => m.ToDto()).ToList();

        return new PagedResponse<ApplicationModuleDto>
        {
            Data = dtos,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalRecords = result.TotalCount,
            TotalPages = result.TotalPages
        };
    }

    public async Task<List<ApplicationModuleDto>> GetByCategoryAsync(Guid categoryId)
    {
        var modules = await _repository.GetByCategoryAsync(categoryId);
        return modules.Select(m => m.ToDto()).ToList();
    }

    public async Task<ApplicationModuleDto?> GetByIdAsync(Guid id)
    {
        var module = await _repository.GetWithMenusAsync(id);
        if (module == null) return null;

        return module.ToDto();
    }

    public async Task<ApplicationModuleDto?> GetByCodeAsync(string code)
    {
        var module = await _repository.GetByCodeAsync(code);
        if (module == null) return null;

        return module.ToDto();
    }

    public async Task<ApplicationModuleDto> CreateAsync(CreateApplicationModuleRequest request, Guid? createdBy)
    {
        var module = request.ToEntity(createdBy);

        await _repository.AddAsync(module);

        return module.ToDto();
    }

    public async Task<ApplicationModuleDto?> UpdateAsync(Guid id, UpdateApplicationModuleRequest request, Guid? updatedBy)
    {
        var module = await _repository.GetByIdAsync(id);
        if (module == null) return null;

        module.UpdateFromRequest(request, updatedBy);

        await _repository.UpdateAsync(module);

        return module.ToDto();
    }

    public async Task<bool> DeleteAsync(Guid id, Guid? deletedBy)
    {
        var module = await _repository.GetByIdAsync(id);
        if (module == null) return false;

        module.UpdatedBy = deletedBy;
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
