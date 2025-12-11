using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Repositories.Interfaces;

public interface IParameterRepository : IGenericRepository<Parameter>
{
    Task<Parameter?> GetByCodeAsync(string code);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
}
