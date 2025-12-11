using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Extensions.Mappings;

public static class ApplicationModuleMappingExtensions
{
    public static ApplicationModuleDto ToDto(this ApplicationModule module)
    {
        return new ApplicationModuleDto
        {
            Id = module.Id,
            CategoryId = module.CategoryId,
            CategoryName = module.Category?.Name ?? string.Empty,
            Code = module.Code,
            Name = module.Name,
            Description = module.Description,
            Route = module.Route,
            Icon = module.Icon,
            OrderIndex = module.OrderIndex,
            Status = module.Status
        };
    }

    public static List<ApplicationModuleDto> ToDto(this IEnumerable<ApplicationModule> modules)
    {
        return modules.Select(m => m.ToDto()).ToList();
    }

    public static ApplicationModule ToEntity(this CreateApplicationModuleRequest request, Guid? createdBy = null)
    {
        return new ApplicationModule
        {
            CategoryId = request.CategoryId,
            Code = request.Code.ToUpper(),
            Name = request.Name,
            Description = request.Description,
            Route = request.Route,
            Icon = request.Icon,
            OrderIndex = request.OrderIndex,
            CreatedBy = createdBy
        };
    }

    public static void UpdateFromRequest(this ApplicationModule module, UpdateApplicationModuleRequest request, Guid? updatedBy = null)
    {
        module.CategoryId = request.CategoryId;
        module.Code = request.Code.ToUpper();
        module.Name = request.Name;
        module.Description = request.Description;
        module.Route = request.Route;
        module.Icon = request.Icon;
        module.OrderIndex = request.OrderIndex;
        module.Status = request.Status;
        module.UpdatedBy = updatedBy;
    }
}
