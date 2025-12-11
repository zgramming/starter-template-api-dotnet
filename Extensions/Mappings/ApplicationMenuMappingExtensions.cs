using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Extensions.Mappings;

public static class ApplicationMenuMappingExtensions
{
    public static ApplicationMenuDto ToDto(this ApplicationMenu menu)
    {
        return new ApplicationMenuDto
        {
            Id = menu.Id,
            ModuleId = menu.ModuleId,
            ModuleName = menu.Module?.Name ?? string.Empty,
            ParentId = menu.ParentId,
            Code = menu.Code,
            Name = menu.Name,
            Description = menu.Description,
            Route = menu.Route,
            Icon = menu.Icon,
            OrderIndex = menu.OrderIndex,
            Status = menu.Status,
            Submenus = menu.Submenus?.Where(s => s.Status).Select(s => s.ToDto()).ToList() ?? new List<ApplicationMenuDto>()
        };
    }

    public static List<ApplicationMenuDto> ToDto(this IEnumerable<ApplicationMenu> menus)
    {
        return menus.Select(m => m.ToDto()).ToList();
    }

    public static ApplicationMenu ToEntity(this CreateApplicationMenuRequest request, Guid? createdBy = null)
    {
        return new ApplicationMenu
        {
            ModuleId = request.ModuleId,
            ParentId = request.ParentId,
            Code = request.Code.ToUpper(),
            Name = request.Name,
            Description = request.Description,
            Route = request.Route,
            Icon = request.Icon,
            OrderIndex = request.OrderIndex,
            CreatedBy = createdBy
        };
    }

    public static void UpdateFromRequest(this ApplicationMenu menu, UpdateApplicationMenuRequest request, Guid? updatedBy = null)
    {
        menu.ModuleId = request.ModuleId;
        menu.ParentId = request.ParentId;
        menu.Code = request.Code.ToUpper();
        menu.Name = request.Name;
        menu.Description = request.Description;
        menu.Route = request.Route;
        menu.Icon = request.Icon;
        menu.OrderIndex = request.OrderIndex;
        menu.Status = request.Status;
        menu.UpdatedBy = updatedBy;
    }
}
