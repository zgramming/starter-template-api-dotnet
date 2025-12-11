using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Repositories.Interfaces;

public interface IAccessModuleRepository : IGenericRepository<AccessModule>
{
    Task<AccessModule?> GetByUserAndModuleAsync(Guid userId, Guid moduleId);
    Task<List<AccessModule>> GetByUserAsync(Guid userId);
    Task<bool> ExistsAsync(Guid userId, Guid moduleId);
}
