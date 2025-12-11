using Microsoft.EntityFrameworkCore;
using StarterPackAPIV2.Data;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;

namespace StarterPackAPIV2.Repositories;

public class ApplicationModuleRepository(ApplicationDbContext context) : GenericRepository<ApplicationModule>(context), IApplicationModuleRepository
{

    public async Task<ApplicationModule?> GetByCodeAsync(string code)
    {
        return await _dbSet
            .Include(m => m.Category)
            .FirstOrDefaultAsync(m => m.Code == code && m.Status);
    }

    public async Task<ApplicationModule?> GetWithMenusAsync(Guid id)
    {
        return await _dbSet
            .Include(m => m.Category)
            .Include(m => m.ApplicationMenus.Where(menu => menu.Status))
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<List<ApplicationModule>> GetByCategoryAsync(Guid categoryId)
    {
        return await _dbSet
            .Include(m => m.Category)
            .Where(m => m.CategoryId == categoryId && m.Status)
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
