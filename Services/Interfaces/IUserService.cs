using StarterPackAPIV2.Models.DTOs;

namespace StarterPackAPIV2.Services.Interfaces;

public interface IUserService
{
    Task<PagedResponse<UserDto>> GetAllAsync(PagedRequest request);
    Task<UserDto?> GetByIdAsync(Guid id);
    Task<UserDto?> GetByUsernameAsync(string username);
    Task<UserDto> CreateAsync(CreateUserRequest request, Guid? createdBy);
    Task<UserDto?> UpdateAsync(Guid id, UpdateUserRequest request, Guid? updatedBy);
    Task<bool> DeleteAsync(Guid id, Guid? deletedBy);
    Task<bool> ChangePasswordAsync(Guid id, string newPassword, Guid? updatedBy);
    Task<bool> UsernameExistsAsync(string username, Guid? excludeUserId = null);
    Task<bool> EmailExistsAsync(string email, Guid? excludeUserId = null);
}
