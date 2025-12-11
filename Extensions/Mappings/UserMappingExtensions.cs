using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Extensions.Mappings;

/// <summary>
/// Extension methods untuk User entity mapping
/// </summary>
public static class UserMappingExtensions
{
    /// <summary>
    /// Convert User entity to UserDto (for auth response)
    /// </summary>
    public static UserDto ToDto(this User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName ?? string.Empty,
            RoleCode = user.Role?.Code ?? string.Empty,
            RoleName = user.Role?.Name ?? string.Empty
        };
    }

    /// <summary>
    /// Convert User entity to UserDetailDto (for management)
    /// </summary>
    public static UserDetailDto ToDetailDto(this User user)
    {
        return new UserDetailDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            RoleId = user.RoleId,
            RoleCode = user.Role?.Code ?? string.Empty,
            RoleName = user.Role?.Name ?? string.Empty,
            LastLogin = user.LastLogin,
            Status = user.Status,
            CreatedAt = user.CreatedAt
        };
    }

    /// <summary>
    /// Convert list of User entities to list of UserDetailDtos
    /// </summary>
    public static List<UserDetailDto> ToDetailDto(this IEnumerable<User> users)
    {
        return users.Select(u => u.ToDetailDto()).ToList();
    }

    /// <summary>
    /// Convert CreateUserRequest to User entity (without password hash)
    /// </summary>
    public static User ToEntity(this CreateUserRequest request, string passwordHash, Guid? createdBy = null)
    {
        return new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = passwordHash,
            FullName = request.FullName,
            RoleId = request.RoleId,
            Status = true,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Update User entity from UpdateUserRequest
    /// </summary>
    public static void UpdateFromRequest(this User user, UpdateUserRequest request, Guid? updatedBy = null)
    {
        user.Email = request.Email;
        user.FullName = request.FullName;
        user.RoleId = request.RoleId;
        user.Status = request.Status;
        user.UpdatedBy = updatedBy;
        user.UpdatedAt = DateTime.UtcNow;
    }
}
