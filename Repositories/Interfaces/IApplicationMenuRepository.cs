using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Repositories.Interfaces;

public interface IApplicationMenuRepository : IGenericRepository<ApplicationMenu>
{
    Task<ApplicationMenu?> GetByCodeAsync(string code);
    Task<List<ApplicationMenu>> GetMenusWithSubmenusByModuleAsync(Guid moduleId);
    Task<List<ApplicationMenu>> GetAllMenusWithRelationsAsync();
    Task<ApplicationMenu?> GetMenuWithDetailsAsync(Guid id);
    Task<List<ApplicationMenu>> GetRootMenusAsync();
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
}
