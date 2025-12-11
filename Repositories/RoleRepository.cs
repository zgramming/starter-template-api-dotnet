using Microsoft.EntityFrameworkCore;
using StarterPackAPIV2.Data;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;

namespace StarterPackAPIV2.Repositories;

public class RoleRepository(ApplicationDbContext context) : GenericRepository<Role>(context), IRoleRepository
{

    public async Task<Role?> GetByCodeAsync(string code)
    {
        return await _dbSet
            .FirstOrDefaultAsync(r => r.Code == code && r.Status);
    }

    public async Task<bool> CodeExistsAsync(string code, Guid? excludeRoleId = null)
    {
        var query = _dbSet.Where(r => r.Code == code && r.Status);

        if (excludeRoleId.HasValue)
        {
            query = query.Where(r => r.Id != excludeRoleId.Value);
        }

        return await query.AnyAsync();
    }
}
