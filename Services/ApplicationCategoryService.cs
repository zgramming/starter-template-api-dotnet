using StarterPackAPIV2.Extensions.Mappings;
using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Models.Common;
using StarterPackAPIV2.Repositories.Interfaces;

using StarterPackAPIV2.Services.Interfaces;

namespace StarterPackAPIV2.Services;

public class ApplicationCategoryService(IApplicationCategoryRepository repository) : IApplicationCategoryService
{
    private readonly IApplicationCategoryRepository _repository = repository;

    public async Task<PagedResponse<ApplicationCategoryDto>> GetAllAsync(PagedRequest request)
    {
        var result = await _repository.GetPagedAsync(
            pageNumber: request.PageNumber,
            pageSize: request.PageSize,
            filter: c => c.Status,
            orderBy: request.SortBy switch
            {
                "code" => q => request.SortDescending ? q.OrderByDescending(c => c.Code) : q.OrderBy(c => c.Code),
                "name" => q => request.SortDescending ? q.OrderByDescending(c => c.Name) : q.OrderBy(c => c.Name),
                _ => q => q.OrderBy(c => c.OrderIndex).ThenBy(c => c.Name)
            }
        );

        var dtos = result.Items.ToDto();

        return new PagedResponse<ApplicationCategoryDto>
        {
            Data = dtos,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalRecords = result.TotalCount,
            TotalPages = result.TotalPages
        };
    }

    public async Task<ApplicationCategoryDto?> GetByIdAsync(Guid id)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category == null) return null;

        return category.ToDto();
    }

    public async Task<ApplicationCategoryDto?> GetByCodeAsync(string code)
    {
        var category = await _repository.GetByCodeAsync(code);
        if (category == null) return null;

        return category.ToDto();
    }

    public async Task<ApplicationCategoryDto> CreateAsync(CreateApplicationCategoryRequest request, Guid? createdBy)
    {
        var category = request.ToEntity(createdBy);

        await _repository.AddAsync(category);

        return category.ToDto();
    }

    public async Task<ApplicationCategoryDto?> UpdateAsync(Guid id, UpdateApplicationCategoryRequest request, Guid? updatedBy)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category == null) return null;

        category.UpdateFromRequest(request, updatedBy);

        await _repository.UpdateAsync(category);

        return category.ToDto();
    }

    public async Task<bool> DeleteAsync(Guid id, Guid? deletedBy)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category == null) return false;

        category.UpdatedBy = deletedBy;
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
