using Microsoft.EntityFrameworkCore;
using StarterPackAPIV2.Data;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;

namespace StarterPackAPIV2.Repositories;

public class RefreshTokenRepository(ApplicationDbContext context) : GenericRepository<RefreshToken>(context), IRefreshTokenRepository
{

    public async Task<RefreshToken?> GetByTokenAsync(string token)
    {
        return await _dbSet
            .Include(rt => rt.User)
                .ThenInclude(u => u.Role)
            .FirstOrDefaultAsync(rt => rt.Token == token && rt.Status);
    }

    public async Task<List<RefreshToken>> GetActiveByUserAsync(Guid userId)
    {
        return await _dbSet
            .Where(rt => rt.UserId == userId && rt.Status && !rt.IsRevoked && rt.ExpiresAt > DateTime.UtcNow)
            .OrderByDescending(rt => rt.CreatedAt)
            .ToListAsync();
    }

    public async Task RevokeAllUserTokensAsync(Guid userId)
    {
        var tokens = await _dbSet
            .Where(rt => rt.UserId == userId && rt.Status && !rt.IsRevoked)
            .ToListAsync();

        foreach (var token in tokens)
        {
            token.IsRevoked = true;
        }

        await _context.SaveChangesAsync();
    }

    public async Task<bool> TokenExistsAsync(string token)
    {
        return await _dbSet
            .AnyAsync(rt => rt.Token == token && rt.Status);
    }
}
