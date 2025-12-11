using Microsoft.EntityFrameworkCore;
using StarterPackAPIV2.Data;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;

namespace StarterPackAPIV2.Repositories;

public class AccessModuleRepository(ApplicationDbContext context) : GenericRepository<AccessModule>(context), IAccessModuleRepository
{

    public async Task<AccessModule?> GetByUserAndModuleAsync(Guid userId, Guid moduleId)
    {
        return await _dbSet
            .Include(am => am.User)
            .Include(am => am.Module)
            .FirstOrDefaultAsync(am => am.UserId == userId && am.ModuleId == moduleId && am.Status);
    }

    public async Task<List<AccessModule>> GetByUserAsync(Guid userId)
    {
        return await _dbSet
            .Include(am => am.Module)
            .Where(am => am.UserId == userId && am.Status)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(Guid userId, Guid moduleId)
    {
        return await _dbSet
            .AnyAsync(am => am.UserId == userId && am.ModuleId == moduleId && am.Status);
    }
}
