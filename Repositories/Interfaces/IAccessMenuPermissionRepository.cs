using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Repositories.Interfaces;

public interface IAccessMenuPermissionRepository : IGenericRepository<AccessMenuPermission>
{
    Task<List<AccessMenuPermission>> GetByAccessMenuAsync(Guid accessMenuId);
    Task<AccessMenuPermission?> GetByAccessMenuAndPermissionAsync(Guid accessMenuId, Guid permissionTypeId);
    Task<bool> ExistsAsync(Guid accessMenuId, Guid permissionTypeId);
}
