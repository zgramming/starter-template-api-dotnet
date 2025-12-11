using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Repositories.Interfaces;

public interface IPermissionTypeRepository : IGenericRepository<PermissionType>
{
    Task<PermissionType?> GetByCodeAsync(string code);
    Task<List<PermissionType>> GetByCodesAsync(List<string> codes);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
}
