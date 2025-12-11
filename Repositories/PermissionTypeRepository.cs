using Microsoft.EntityFrameworkCore;
using StarterPackAPIV2.Data;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;

namespace StarterPackAPIV2.Repositories;

public class PermissionTypeRepository(ApplicationDbContext context) : GenericRepository<PermissionType>(context), IPermissionTypeRepository
{

    public async Task<PermissionType?> GetByCodeAsync(string code)
    {
        return await _dbSet
            .FirstOrDefaultAsync(p => p.Code == code && p.Status);
    }

    public async Task<List<PermissionType>> GetByCodesAsync(List<string> codes)
    {
        return await _dbSet
            .Where(p => codes.Contains(p.Code) && p.Status)
            .ToListAsync();
    }

    public async Task<bool> CodeExistsAsync(string code, Guid? excludeId = null)
    {
        var query = _dbSet.Where(p => p.Code == code && p.Status);

        if (excludeId.HasValue)
        {
            query = query.Where(p => p.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }
}
