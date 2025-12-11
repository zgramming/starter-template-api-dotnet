using StarterPackAPIV2.Extensions.Mappings;
using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Models.Common;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;
using StarterPackAPIV2.Services.Interfaces;

namespace StarterPackAPIV2.Services;

public class ApplicationMenuService(IApplicationMenuRepository repository) : IApplicationMenuService
{
    private readonly IApplicationMenuRepository _repository = repository;

    public async Task<PagedResponse<ApplicationMenuDto>> GetAllAsync(PagedRequest request)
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
            }
        );

        var dtos = result.Items.Select(m => m.ToDto()).ToList();

        return new PagedResponse<ApplicationMenuDto>
        {
            Data = dtos,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalRecords = result.TotalCount,
            TotalPages = result.TotalPages
        };
    }

    public async Task<List<ApplicationMenuDto>> GetByModuleAsync(Guid moduleId)
    {
        var menus = await _repository.GetMenusWithSubmenusByModuleAsync(moduleId);
        return menus.Select(m => m.ToDto()).ToList();
    }

    public async Task<ApplicationMenuDto?> GetByIdAsync(Guid id)
    {
        var menu = await _repository.GetMenuWithDetailsAsync(id);
        if (menu == null) return null;

        return menu.ToDto();
    }

    public async Task<ApplicationMenuDto?> GetByCodeAsync(string code)
    {
        var menu = await _repository.GetByCodeAsync(code);
        if (menu == null) return null;

        return menu.ToDto();
    }

    public async Task<ApplicationMenuDto> CreateAsync(CreateApplicationMenuRequest request, Guid? createdBy)
    {
        var menu = request.ToEntity(createdBy);

        await _repository.AddAsync(menu);

        return menu.ToDto();
    }

    public async Task<ApplicationMenuDto?> UpdateAsync(Guid id, UpdateApplicationMenuRequest request, Guid? updatedBy)
    {
        var menu = await _repository.GetByIdAsync(id);
        if (menu == null) return null;

        menu.UpdateFromRequest(request, updatedBy);

        await _repository.UpdateAsync(menu);

        return menu.ToDto();
    }

    public async Task<bool> DeleteAsync(Guid id, Guid? deletedBy)
    {
        var menu = await _repository.GetByIdAsync(id);
        if (menu == null) return false;

        menu.UpdatedBy = deletedBy;
        await _repository.DeleteAsync(id);
        return true;
    }

    public async Task<bool> CodeExistsAsync(string code, Guid? excludeId = null)
    {
        return await _repository.CodeExistsAsync(code, excludeId);
    }
}
