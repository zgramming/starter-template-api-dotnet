using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Extensions.Mappings;

/// <summary>
/// Extension methods untuk Role entity mapping
/// Lebih simple & maintainable daripada AutoMapper untuk kasus simple mapping
/// </summary>
public static class RoleMappingExtensions
{
    /// <summary>
    /// Convert Role entity to RoleDto
    /// </summary>
    public static RoleDto ToDto(this Role role)
    {
        return new RoleDto
        {
            Id = role.Id,
            Code = role.Code,
            Name = role.Name,
            Description = role.Description,
            Status = role.Status
        };
    }

    /// <summary>
    /// Convert list of Role entities to list of RoleDtos
    /// </summary>
    public static List<RoleDto> ToDto(this IEnumerable<Role> roles)
    {
        return roles.Select(r => r.ToDto()).ToList();
    }

    /// <summary>
    /// Convert CreateRoleRequest to Role entity
    /// </summary>
    public static Role ToEntity(this CreateRoleRequest request, Guid? createdBy = null)
    {
        return new Role
        {
            Code = request.Code.ToUpper(),
            Name = request.Name,
            Description = request.Description,
            Status = true,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Update Role entity from UpdateRoleRequest
    /// </summary>
    public static void UpdateFromRequest(this Role role, UpdateRoleRequest request, Guid? updatedBy = null)
    {
        role.Code = request.Code.ToUpper();
        role.Name = request.Name;
        role.Description = request.Description;
        role.UpdatedBy = updatedBy;
        role.UpdatedAt = DateTime.UtcNow;
    }
}
