using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Repositories.Interfaces;

public interface IRefreshTokenRepository : IGenericRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task<List<RefreshToken>> GetActiveByUserAsync(Guid userId);
    Task RevokeAllUserTokensAsync(Guid userId);
    Task<bool> TokenExistsAsync(string token);
}
