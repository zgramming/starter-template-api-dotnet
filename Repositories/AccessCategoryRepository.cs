using Microsoft.EntityFrameworkCore;
using StarterPackAPIV2.Data;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;

namespace StarterPackAPIV2.Repositories;

public class AccessCategoryRepository(ApplicationDbContext context) : GenericRepository<AccessCategory>(context), IAccessCategoryRepository
{

    public async Task<AccessCategory?> GetByUserAndCategoryAsync(Guid userId, Guid categoryId)
    {
        return await _dbSet
            .Include(ac => ac.User)
            .Include(ac => ac.Category)
            .FirstOrDefaultAsync(ac => ac.UserId == userId && ac.CategoryId == categoryId && ac.Status);
    }

    public async Task<List<AccessCategory>> GetByUserAsync(Guid userId)
    {
        return await _dbSet
            .Include(ac => ac.Category)
            .Where(ac => ac.UserId == userId && ac.Status)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(Guid userId, Guid categoryId)
    {
        return await _dbSet
            .AnyAsync(ac => ac.UserId == userId && ac.CategoryId == categoryId && ac.Status);
    }
}
