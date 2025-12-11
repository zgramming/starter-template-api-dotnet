using Microsoft.EntityFrameworkCore;
using StarterPackAPIV2.Data;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;

namespace StarterPackAPIV2.Repositories;

public class ApplicationCategoryRepository(ApplicationDbContext context) : GenericRepository<ApplicationCategory>(context), IApplicationCategoryRepository
{

    public async Task<ApplicationCategory?> GetByCodeAsync(string code)
    {
        return await _dbSet
            .FirstOrDefaultAsync(c => c.Code == code && c.Status);
    }

    public async Task<ApplicationCategory?> GetWithModulesAsync(Guid id)
    {
        return await _dbSet
            .Include(c => c.ApplicationModules.Where(m => m.Status))
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> CodeExistsAsync(string code, Guid? excludeId = null)
    {
        var query = _dbSet.Where(c => c.Code == code && c.Status);

        if (excludeId.HasValue)
        {
            query = query.Where(c => c.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }
}
