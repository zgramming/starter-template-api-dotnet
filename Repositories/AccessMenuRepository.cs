using Microsoft.EntityFrameworkCore;
using StarterPackAPIV2.Data;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;

namespace StarterPackAPIV2.Repositories;

public class AccessMenuRepository(ApplicationDbContext context) : GenericRepository<AccessMenu>(context), IAccessMenuRepository
{

    public async Task<List<AccessMenu>> GetUserMenuAccessAsync(Guid userId)
    {
        return await _dbSet
            .Include(am => am.Menu)
                .ThenInclude(m => m.Category)
            .Include(am => am.Menu)
                .ThenInclude(m => m.Module)
            .Include(am => am.Permissions)
                .ThenInclude(p => p.PermissionType)
            .Where(am => am.UserId == userId && am.Status)
            .ToListAsync();
    }

    public async Task<AccessMenu?> GetWithPermissionsAsync(Guid id)
    {
        return await _dbSet
            .Include(am => am.User)
            .Include(am => am.Menu)
            .Include(am => am.Permissions)
                .ThenInclude(p => p.PermissionType)
            .FirstOrDefaultAsync(am => am.Id == id);
    }

    public async Task<AccessMenu?> GetUserMenuAccessByMenuIdAsync(Guid userId, Guid menuId)
    {
        return await _dbSet
            .Include(am => am.Permissions)
                .ThenInclude(p => p.PermissionType)
            .FirstOrDefaultAsync(am => am.UserId == userId && am.MenuId == menuId && am.Status);
    }

    public async Task<List<AccessMenu>> GetByUserAsync(Guid userId)
    {
        return await _dbSet
            .Include(am => am.Menu)
            .Include(am => am.Permissions)
                .ThenInclude(p => p.PermissionType)
            .Where(am => am.UserId == userId && am.Status)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(Guid userId, Guid menuId)
    {
        return await _dbSet
            .AnyAsync(am => am.UserId == userId && am.MenuId == menuId && am.Status);
    }
}
