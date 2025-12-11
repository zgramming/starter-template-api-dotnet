using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Extensions.Mappings;

/// <summary>
/// Extension methods untuk ApplicationCategory entity mapping
/// </summary>
public static class ApplicationCategoryMappingExtensions
{
    public static ApplicationCategoryDto ToDto(this ApplicationCategory category)
    {
        return new ApplicationCategoryDto
        {
            Id = category.Id,
            Code = category.Code,
            Name = category.Name,
            Description = category.Description,
            OrderIndex = category.OrderIndex,
            Route = category.Route,
            Icon = category.Icon,
            Status = category.Status
        };
    }

    public static List<ApplicationCategoryDto> ToDto(this IEnumerable<ApplicationCategory> categories)
    {
        return categories.Select(c => c.ToDto()).ToList();
    }

    public static ApplicationCategory ToEntity(this CreateApplicationCategoryRequest request, Guid? createdBy = null)
    {
        return new ApplicationCategory
        {
            Code = request.Code.ToUpper(),
            Name = request.Name,
            Description = request.Description,
            OrderIndex = request.OrderIndex,
            Route = request.Route,
            Icon = request.Icon,
            Status = true,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static void UpdateFromRequest(this ApplicationCategory category, UpdateApplicationCategoryRequest request, Guid? updatedBy = null)
    {
        category.Code = request.Code.ToUpper();
        category.Name = request.Name;
        category.Description = request.Description;
        category.OrderIndex = request.OrderIndex;
        category.Route = request.Route;
        category.Icon = request.Icon;
        category.UpdatedBy = updatedBy;
        category.UpdatedAt = DateTime.UtcNow;
    }
}
