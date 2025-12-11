using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Repositories.Interfaces;

public interface IApplicationModuleRepository : IGenericRepository<ApplicationModule>
{
    Task<ApplicationModule?> GetByCodeAsync(string code);
    Task<ApplicationModule?> GetWithMenusAsync(Guid id);
    Task<List<ApplicationModule>> GetByCategoryAsync(Guid categoryId);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
}
