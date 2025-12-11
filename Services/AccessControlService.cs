using Microsoft.EntityFrameworkCore;
using StarterPackAPIV2.Constants;
using StarterPackAPIV2.Data;
using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Services.Interfaces;

namespace StarterPackAPIV2.Services;

public class AccessControlService(ApplicationDbContext context, ILogger<AccessControlService> logger) : IAccessControlService
{
    private readonly ApplicationDbContext _context = context;
    private readonly ILogger<AccessControlService> _logger = logger;

    public async Task<bool> HasCategoryAccessAsync(Guid userId, Guid categoryId)
    {
        // Check if user is SUPERADMIN (full access)
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user?.Role.Code == RoleCodes.SuperAdmin)
            return true;

        // Check specific access
        return await _context.AccessCategories
            .AnyAsync(ac => ac.UserId == userId && ac.CategoryId == categoryId && ac.Status);
    }

    public async Task<bool> HasModuleAccessAsync(Guid userId, Guid moduleId)
    {
        // Check if user is SUPERADMIN (full access)
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user?.Role.Code == RoleCodes.SuperAdmin)
            return true;

        // Check specific access
        return await _context.AccessModules
            .AnyAsync(am => am.UserId == userId && am.ModuleId == moduleId && am.Status);
    }

    public async Task<bool> HasMenuAccessAsync(Guid userId, Guid menuId)
    {
        // Check if user is SUPERADMIN (full access)
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user?.Role.Code == RoleCodes.SuperAdmin)
            return true;

        // Check specific access
        return await _context.AccessMenus
            .AnyAsync(am => am.UserId == userId && am.MenuId == menuId && am.Status);
    }

    public async Task<List<string>> GetMenuPermissionsAsync(Guid userId, Guid menuId)
    {
        // SUPERADMIN has all permissions
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user?.Role.Code == RoleCodes.SuperAdmin)
        {
            return await _context.PermissionTypes
                .Where(pt => pt.Status)
                .Select(pt => pt.Code)
                .ToListAsync();
        }

        // Get user's specific permissions for this menu
        var permissions = await _context.AccessMenuPermissions
            .Where(amp => amp.AccessMenu.UserId == userId
                       && amp.AccessMenu.MenuId == menuId
                       && amp.Status)
            .Select(amp => amp.PermissionType.Code)
            .ToListAsync();

        return permissions;
    }

    public async Task<bool> HasPermissionAsync(Guid userId, Guid menuId, string permissionCode)
    {
        // Check if user is SUPERADMIN (full access)
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user?.Role.Code == RoleCodes.SuperAdmin)
            return true;

        // Check specific permission
        return await _context.AccessMenuPermissions
            .AnyAsync(amp => amp.AccessMenu.UserId == userId
                          && amp.AccessMenu.MenuId == menuId
                          && amp.PermissionType.Code == permissionCode
                          && amp.Status);
    }

    public async Task GrantCategoryAccessAsync(Guid userId, Guid categoryId, Guid? createdBy)
    {
        var existing = await _context.AccessCategories
            .FirstOrDefaultAsync(ac => ac.UserId == userId && ac.CategoryId == categoryId);

        if (existing != null)
        {
            existing.Status = true;
            existing.UpdatedBy = createdBy;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            var access = new AccessCategory
            {
                UserId = userId,
                CategoryId = categoryId,
                CreatedBy = createdBy
            };
            await _context.AccessCategories.AddAsync(access);
        }

        await _context.SaveChangesAsync();
    }

    public async Task GrantModuleAccessAsync(Guid userId, Guid moduleId, Guid? createdBy)
    {
        var existing = await _context.AccessModules
            .FirstOrDefaultAsync(am => am.UserId == userId && am.ModuleId == moduleId);

        if (existing != null)
        {
            existing.Status = true;
            existing.UpdatedBy = createdBy;
            existing.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            var access = new AccessModule
            {
                UserId = userId,
                ModuleId = moduleId,
                CreatedBy = createdBy
            };
            await _context.AccessModules.AddAsync(access);
        }

        await _context.SaveChangesAsync();
    }

    public async Task GrantMenuAccessAsync(Guid userId, Guid menuId, List<string> permissionCodes, Guid? createdBy)
    {
        var existing = await _context.AccessMenus
            .Include(am => am.Permissions)
            .FirstOrDefaultAsync(am => am.UserId == userId && am.MenuId == menuId);

        AccessMenu accessMenu;

        if (existing != null)
        {
            existing.Status = true;
            existing.UpdatedBy = createdBy;
            existing.UpdatedAt = DateTime.UtcNow;
            accessMenu = existing;
        }
        else
        {
            accessMenu = new AccessMenu
            {
                UserId = userId,
                MenuId = menuId,
                CreatedBy = createdBy
            };
            await _context.AccessMenus.AddAsync(accessMenu);
            await _context.SaveChangesAsync(); // Save to get accessMenu.Id
        }

        // Add permissions
        foreach (var permCode in permissionCodes)
        {
            var permission = await _context.PermissionTypes
                .FirstOrDefaultAsync(p => p.Code == permCode);

            if (permission != null)
            {
                var existingPerm = await _context.AccessMenuPermissions
                    .FirstOrDefaultAsync(mp => mp.AccessMenuId == accessMenu.Id && mp.PermissionTypeId == permission.Id);

                if (existingPerm == null)
                {
                    await _context.AccessMenuPermissions.AddAsync(new AccessMenuPermission
                    {
                        AccessMenuId = accessMenu.Id,
                        PermissionTypeId = permission.Id,
                        CreatedBy = createdBy
                    });
                }
            }
        }

        await _context.SaveChangesAsync();
    }

    public async Task<UserMenuStructureDto> GetUserMenuStructureAsync(Guid userId)
    {
        var structure = new UserMenuStructureDto();
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            return structure;

        // SUPERADMIN gets all menus
        if (user.Role?.Code == RoleCodes.SuperAdmin)
        {
            var allCategories = await _context.ApplicationCategories
                .Where(c => c.Status)
                .OrderBy(c => c.OrderIndex)
                .ToListAsync();

            foreach (var category in allCategories)
            {
                var categoryDto = new MenuCategoryDto
                {
                    Id = category.Id,
                    Code = category.Code,
                    Name = category.Name,
                    Route = category.Route,
                    Icon = category.Icon,
                    OrderIndex = category.OrderIndex
                };

                var modules = await _context.ApplicationModules
                    .Where(m => m.CategoryId == category.Id && m.Status)
                    .OrderBy(m => m.OrderIndex)
                    .ToListAsync();

                foreach (var module in modules)
                {
                    var moduleDto = new MenuModuleDto
                    {
                        Id = module.Id,
                        Code = module.Code,
                        Name = module.Name,
                        Route = module.Route,
                        Icon = module.Icon,
                        OrderIndex = module.OrderIndex
                    };

                    var menus = await _context.ApplicationMenus
                        .Include(m => m.Submenus)
                        .Where(m => m.ModuleId == module.Id && m.ParentId == null && m.Status)
                        .OrderBy(m => m.OrderIndex)
                        .ToListAsync();

                    var allPermissions = new List<string> { "VIEW", "ADD", "EDIT", "DELETE", "PRINT", "APPROVE", "CANCEL", "IMPORT", "EXPORT" };
                    moduleDto.Menus = menus.Select(m => MapToMenuItemDto(m, allPermissions)).ToList();

                    categoryDto.Modules.Add(moduleDto);
                }

                structure.Categories.Add(categoryDto);
            }
        }
        else
        {
            // Get user's specific access
            var userMenuAccess = await _context.AccessMenus
                .Include(am => am.Menu)
                    .ThenInclude(m => m.Category)
                .Include(am => am.Menu)
                    .ThenInclude(m => m.Module)
                .Include(am => am.Menu)
                    .ThenInclude(m => m.Submenus)
                .Include(am => am.Permissions)
                    .ThenInclude(p => p.PermissionType)
                .Where(am => am.UserId == userId && am.Status)
                .ToListAsync();

            var groupedByCategory = userMenuAccess
                .GroupBy(am => am.Menu.Category)
                .OrderBy(g => g.Key.OrderIndex);

            foreach (var categoryGroup in groupedByCategory)
            {
                var categoryDto = new MenuCategoryDto
                {
                    Id = categoryGroup.Key.Id,
                    Code = categoryGroup.Key.Code,
                    Name = categoryGroup.Key.Name,
                    Route = categoryGroup.Key.Route,
                    Icon = categoryGroup.Key.Icon,
                    OrderIndex = categoryGroup.Key.OrderIndex
                };

                var groupedByModule = categoryGroup
                    .GroupBy(am => am.Menu.Module)
                    .OrderBy(g => g.Key.OrderIndex);

                foreach (var moduleGroup in groupedByModule)
                {
                    var moduleDto = new MenuModuleDto
                    {
                        Id = moduleGroup.Key.Id,
                        Code = moduleGroup.Key.Code,
                        Name = moduleGroup.Key.Name,
                        Route = moduleGroup.Key.Route,
                        Icon = moduleGroup.Key.Icon,
                        OrderIndex = moduleGroup.Key.OrderIndex
                    };

                    foreach (var access in moduleGroup.Where(am => am.Menu.ParentId == null).OrderBy(am => am.Menu.OrderIndex))
                    {
                        var permissions = access.Permissions
                            .Where(p => p.Status)
                            .Select(p => p.PermissionType.Code)
                            .ToList();

                        moduleDto.Menus.Add(MapToMenuItemDto(access.Menu, permissions));
                    }

                    categoryDto.Modules.Add(moduleDto);
                }

                structure.Categories.Add(categoryDto);
            }
        }

        return structure;
    }

    public async Task<UserAccessSummaryDto?> GetUserAccessSummaryAsync(Guid userId)
    {
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            return null;

        return new UserAccessSummaryDto
        {
            UserId = user.Id,
            Username = user.Username,
            RoleName = user.Role?.Name ?? ""
        };
    }

    public async Task<UserMenuAccessDetailDto?> GetUserMenuAccessDetailAsync(Guid userId, Guid menuId)
    {
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            return null;

        var menu = await _context.ApplicationMenus
            .Include(m => m.Category)
            .Include(m => m.Module)
            .FirstOrDefaultAsync(m => m.Id == menuId);

        if (menu == null)
            return null;

        var allPermissions = await _context.PermissionTypes
            .Where(p => p.Status)
            .ToListAsync();

        var accessMenu = await _context.AccessMenus
            .Include(am => am.Permissions)
            .FirstOrDefaultAsync(am => am.UserId == userId && am.MenuId == menuId);

        return new UserMenuAccessDetailDto
        {
            UserId = user.Id,
            Username = user.Username,
            RoleName = user.Role?.Name ?? "",
            MenuId = menu.Id,
            MenuCode = menu.Code,
            MenuName = menu.Name,
            MenuRoute = menu.Route,
            CategoryName = menu.Category?.Name ?? "",
            ModuleName = menu.Module?.Name ?? "",
            HasAccess = accessMenu != null && accessMenu.Status,
            Permissions = allPermissions.Select(p => new PermissionDetailDto
            {
                Code = p.Code,
                Name = p.Name,
                Description = p.Description,
                IsGranted = accessMenu?.Permissions.Any(amp => amp.PermissionTypeId == p.Id) ?? false
            }).ToList()
        };
    }

    private static MenuItemDto MapToMenuItemDto(ApplicationMenu menu, List<string> permissions)
    {
        return new MenuItemDto
        {
            Id = menu.Id,
            Code = menu.Code,
            Name = menu.Name,
            Route = menu.Route,
            Icon = menu.Icon,
            OrderIndex = menu.OrderIndex,
            Permissions = permissions,
            Submenus = [.. menu.Submenus
                .Where(s => s.Status)
                .OrderBy(s => s.OrderIndex)
                .Select(s => MapToMenuItemDto(s, permissions))]
        };
    }
}
