using Microsoft.EntityFrameworkCore;
using StarterPackAPIV2.Data;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;

namespace StarterPackAPIV2.Repositories;

public class ApplicationMenuRepository(ApplicationDbContext context) : GenericRepository<ApplicationMenu>(context), IApplicationMenuRepository
{

    public async Task<ApplicationMenu?> GetByCodeAsync(string code)
    {
        return await _dbSet
            .Include(m => m.Category)
            .Include(m => m.Module)
            .FirstOrDefaultAsync(m => m.Code == code && m.Status);
    }

    public async Task<List<ApplicationMenu>> GetMenusWithSubmenusByModuleAsync(Guid moduleId)
    {
        return await _dbSet
            .Include(m => m.Category)
            .Include(m => m.Module)
            .Include(m => m.Submenus)
            .Where(m => m.ModuleId == moduleId && m.ParentId == null && m.Status)
            .OrderBy(m => m.OrderIndex)
            .ToListAsync();
    }

    public async Task<List<ApplicationMenu>> GetAllMenusWithRelationsAsync()
    {
        return await _dbSet
            .Include(m => m.Category)
            .Include(m => m.Module)
            .Include(m => m.Parent)
            .Include(m => m.Submenus)
            .Where(m => m.Status)
            .OrderBy(m => m.OrderIndex)
            .ToListAsync();
    }

    public async Task<ApplicationMenu?> GetMenuWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(m => m.Category)
            .Include(m => m.Module)
            .Include(m => m.Parent)
            .Include(m => m.Submenus)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<List<ApplicationMenu>> GetRootMenusAsync()
    {
        return await _dbSet
            .Include(m => m.Category)
            .Include(m => m.Module)
            .Where(m => m.ParentId == null && m.Status)
            .OrderBy(m => m.OrderIndex)
            .ToListAsync();
    }

    public async Task<bool> CodeExistsAsync(string code, Guid? excludeId = null)
    {
        var query = _dbSet.Where(m => m.Code == code && m.Status);

        if (excludeId.HasValue)
        {
            query = query.Where(m => m.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }
}
