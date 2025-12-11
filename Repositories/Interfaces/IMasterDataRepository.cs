using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Repositories.Interfaces;

public interface IMasterDataRepository : IGenericRepository<MasterData>
{
    Task<MasterData?> GetByCodeAsync(Guid categoryId, string code);
    Task<List<MasterData>> GetByCategoryAsync(Guid categoryId);
    Task<MasterData?> GetWithParametersAsync(Guid id);
    Task<bool> CodeExistsAsync(Guid categoryId, string code, Guid? excludeId = null);
}
