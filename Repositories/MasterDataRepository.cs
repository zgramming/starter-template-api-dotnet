using Microsoft.EntityFrameworkCore;
using StarterPackAPIV2.Data;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;

namespace StarterPackAPIV2.Repositories;

public class MasterDataRepository(ApplicationDbContext context) : GenericRepository<MasterData>(context), IMasterDataRepository
{

    public async Task<MasterData?> GetByCodeAsync(Guid categoryId, string code)
    {
        return await _dbSet
            .Include(md => md.Category)
            .FirstOrDefaultAsync(md => md.CategoryId == categoryId && md.Code == code && md.Status);
    }

    public async Task<List<MasterData>> GetByCategoryAsync(Guid categoryId)
    {
        return await _dbSet
            .Include(md => md.Category)
            .Where(md => md.CategoryId == categoryId && md.Status)
            .OrderBy(md => md.OrderIndex)
            .ToListAsync();
    }

    public async Task<MasterData?> GetWithParametersAsync(Guid id)
    {
        return await _dbSet
            .Include(md => md.Category)
            .Include(md => md.Parameters.Where(p => p.Status))
            .FirstOrDefaultAsync(md => md.Id == id);
    }

    public async Task<bool> CodeExistsAsync(Guid categoryId, string code, Guid? excludeId = null)
    {
        var query = _dbSet.Where(md => md.CategoryId == categoryId && md.Code == code && md.Status);

        if (excludeId.HasValue)
        {
            query = query.Where(md => md.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }
}
