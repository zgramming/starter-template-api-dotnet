using Microsoft.EntityFrameworkCore;
using StarterPackAPIV2.Data;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;

namespace StarterPackAPIV2.Repositories;

public class AccessMenuPermissionRepository(ApplicationDbContext context) : GenericRepository<AccessMenuPermission>(context), IAccessMenuPermissionRepository
{

    public async Task<List<AccessMenuPermission>> GetByAccessMenuAsync(Guid accessMenuId)
    {
        return await _dbSet
            .Include(amp => amp.PermissionType)
            .Where(amp => amp.AccessMenuId == accessMenuId && amp.Status)
            .ToListAsync();
    }

    public async Task<AccessMenuPermission?> GetByAccessMenuAndPermissionAsync(Guid accessMenuId, Guid permissionTypeId)
    {
        return await _dbSet
            .Include(amp => amp.PermissionType)
            .FirstOrDefaultAsync(amp => amp.AccessMenuId == accessMenuId && amp.PermissionTypeId == permissionTypeId && amp.Status);
    }

    public async Task<bool> ExistsAsync(Guid accessMenuId, Guid permissionTypeId)
    {
        return await _dbSet
            .AnyAsync(amp => amp.AccessMenuId == accessMenuId && amp.PermissionTypeId == permissionTypeId && amp.Status);
    }
}
