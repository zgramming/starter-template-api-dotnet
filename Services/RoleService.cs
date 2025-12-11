using StarterPackAPIV2.Extensions.Mappings;
using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Models.Common;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;
using StarterPackAPIV2.Services.Interfaces;

namespace StarterPackAPIV2.Services;

public class RoleService(IRoleRepository repository) : IRoleService
{
    private readonly IRoleRepository _repository = repository;

    public async Task<PagedResponse<RoleDto>> GetAllAsync(PagedRequest request)
    {
        var result = await _repository.GetPagedAsync(
            pageNumber: request.PageNumber,
            pageSize: request.PageSize,
            filter: r => r.Status,
            orderBy: request.SortBy switch
            {
                "code" => q => request.SortDescending ? q.OrderByDescending(r => r.Code) : q.OrderBy(r => r.Code),
                "name" => q => request.SortDescending ? q.OrderByDescending(r => r.Name) : q.OrderBy(r => r.Name),
                _ => q => q.OrderBy(r => r.Name)
            }
        );

        var dtos = result.Items.ToDto();

        return new PagedResponse<RoleDto>
        {
            Data = dtos,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalRecords = result.TotalCount,
            TotalPages = result.TotalPages
        };
    }

    public async Task<RoleDto?> GetByIdAsync(Guid id)
    {
        var role = await _repository.GetByIdAsync(id);
        if (role == null) return null;

        return role.ToDto();
    }

    public async Task<RoleDto?> GetByCodeAsync(string code)
    {
        var role = await _repository.GetByCodeAsync(code);
        if (role == null) return null;

        return role.ToDto();
    }

    public async Task<RoleDto> CreateAsync(CreateRoleRequest request, Guid? createdBy)
    {
        var role = request.ToEntity(createdBy);

        await _repository.AddAsync(role);

        return role.ToDto();
    }

    public async Task<RoleDto?> UpdateAsync(Guid id, UpdateRoleRequest request, Guid? updatedBy)
    {
        var role = await _repository.GetByIdAsync(id);
        if (role == null) return null;

        role.UpdateFromRequest(request, updatedBy);

        await _repository.UpdateAsync(role);

        return role.ToDto();
    }

    public async Task<bool> DeleteAsync(Guid id, Guid? deletedBy)
    {
        var role = await _repository.GetByIdAsync(id);
        if (role == null) return false;

        role.UpdatedBy = deletedBy;
        await _repository.DeleteAsync(id);
        return true;
    }

    public async Task<bool> DeleteRangeAsync(List<Guid> ids, Guid? deletedBy)
    {
        if (ids == null || !ids.Any()) return false;

        await _repository.DeleteRangeAsync(ids);
        return true;
    }

    public async Task<bool> CodeExistsAsync(string code, Guid? excludeRoleId = null)
    {
        return await _repository.CodeExistsAsync(code, excludeRoleId);
    }
}
