using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Repositories.Interfaces;

public interface IApplicationCategoryRepository : IGenericRepository<ApplicationCategory>
{
    Task<ApplicationCategory?> GetByCodeAsync(string code);
    Task<ApplicationCategory?> GetWithModulesAsync(Guid id);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
}
