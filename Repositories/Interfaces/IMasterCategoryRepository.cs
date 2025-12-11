using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Repositories.Interfaces;

public interface IMasterCategoryRepository : IGenericRepository<MasterCategory>
{
    Task<MasterCategory?> GetByCodeAsync(string code);
    Task<MasterCategory?> GetWithMasterDataAsync(Guid id);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
}
