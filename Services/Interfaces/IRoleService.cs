using StarterPackAPIV2.Models.DTOs;

namespace StarterPackAPIV2.Services.Interfaces;

public interface IRoleService
{
    Task<PagedResponse<RoleDto>> GetAllAsync(PagedRequest request);
    Task<RoleDto?> GetByIdAsync(Guid id);
    Task<RoleDto?> GetByCodeAsync(string code);
    Task<RoleDto> CreateAsync(CreateRoleRequest request, Guid? createdBy);
    Task<RoleDto?> UpdateAsync(Guid id, UpdateRoleRequest request, Guid? updatedBy);
    Task<bool> DeleteAsync(Guid id, Guid? deletedBy);
    Task<bool> DeleteRangeAsync(List<Guid> ids, Guid? deletedBy);
    Task<bool> CodeExistsAsync(string code, Guid? excludeRoleId = null);
}
