using StarterPackAPIV2.Models.DTOs;

namespace StarterPackAPIV2.Services.Interfaces;

public interface IAccessControlService
{
    // Read access checks
    Task<bool> HasCategoryAccessAsync(Guid userId, Guid categoryId);
    Task<bool> HasModuleAccessAsync(Guid userId, Guid moduleId);
    Task<bool> HasMenuAccessAsync(Guid userId, Guid menuId);
    Task<List<string>> GetMenuPermissionsAsync(Guid userId, Guid menuId);
    Task<bool> HasPermissionAsync(Guid userId, Guid menuId, string permissionCode);

    // Grant access operations
    Task GrantCategoryAccessAsync(Guid userId, Guid categoryId, Guid? createdBy);
    Task GrantModuleAccessAsync(Guid userId, Guid moduleId, Guid? createdBy);
    Task GrantMenuAccessAsync(Guid userId, Guid menuId, List<string> permissionCodes, Guid? createdBy);

    // User menu structure
    Task<UserMenuStructureDto> GetUserMenuStructureAsync(Guid userId);
    Task<UserAccessSummaryDto?> GetUserAccessSummaryAsync(Guid userId);
    Task<UserMenuAccessDetailDto?> GetUserMenuAccessDetailAsync(Guid userId, Guid menuId);
}
