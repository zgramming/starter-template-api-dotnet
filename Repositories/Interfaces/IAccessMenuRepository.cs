using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Repositories.Interfaces;

public interface IAccessMenuRepository : IGenericRepository<AccessMenu>
{
    Task<List<AccessMenu>> GetUserMenuAccessAsync(Guid userId);
    Task<AccessMenu?> GetWithPermissionsAsync(Guid id);
    Task<AccessMenu?> GetUserMenuAccessByMenuIdAsync(Guid userId, Guid menuId);
    Task<List<AccessMenu>> GetByUserAsync(Guid userId);
    Task<bool> ExistsAsync(Guid userId, Guid menuId);
}
