using Microsoft.EntityFrameworkCore;
using StarterPackAPIV2.Data;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;

namespace StarterPackAPIV2.Repositories;

public class MasterDataParameterRepository(ApplicationDbContext context) : GenericRepository<MasterDataParameter>(context), IMasterDataParameterRepository
{

    public async Task<MasterDataParameter?> GetByKeyAsync(Guid masterDataId, string key)
    {
        return await _dbSet
            .Include(p => p.MasterData)
            .FirstOrDefaultAsync(p => p.MasterDataId == masterDataId && p.Key == key && p.Status);
    }

    public async Task<List<MasterDataParameter>> GetByMasterDataAsync(Guid masterDataId)
    {
        return await _dbSet
            .Where(p => p.MasterDataId == masterDataId && p.Status)
            .OrderBy(p => p.Key)
            .ToListAsync();
    }

    public async Task<bool> KeyExistsAsync(Guid masterDataId, string key, Guid? excludeId = null)
    {
        var query = _dbSet.Where(p => p.MasterDataId == masterDataId && p.Key == key && p.Status);

        if (excludeId.HasValue)
        {
            query = query.Where(p => p.Id != excludeId.Value);
        }

        return await query.AnyAsync();
    }
}
