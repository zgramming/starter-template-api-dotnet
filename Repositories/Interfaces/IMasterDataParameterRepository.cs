using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Repositories.Interfaces;

public interface IMasterDataParameterRepository : IGenericRepository<MasterDataParameter>
{
    Task<MasterDataParameter?> GetByKeyAsync(Guid masterDataId, string key);
    Task<List<MasterDataParameter>> GetByMasterDataAsync(Guid masterDataId);
    Task<bool> KeyExistsAsync(Guid masterDataId, string key, Guid? excludeId = null);
}
