using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Repositories.Interfaces;

public interface IAccessCategoryRepository : IGenericRepository<AccessCategory>
{
    Task<AccessCategory?> GetByUserAndCategoryAsync(Guid userId, Guid categoryId);
    Task<List<AccessCategory>> GetByUserAsync(Guid userId);
    Task<bool> ExistsAsync(Guid userId, Guid categoryId);
}
