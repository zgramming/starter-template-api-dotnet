using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Repositories.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetWithRoleAsync(Guid id);
    Task<bool> UsernameExistsAsync(string username, Guid? excludeUserId = null);
    Task<bool> EmailExistsAsync(string email, Guid? excludeUserId = null);
}
