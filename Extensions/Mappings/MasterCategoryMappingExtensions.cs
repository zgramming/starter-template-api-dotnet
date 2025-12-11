using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Extensions.Mappings;

public static class MasterCategoryMappingExtensions
{
    public static MasterCategoryDto ToDto(this MasterCategory category)
    {
        return new MasterCategoryDto
        {
            Id = category.Id,
            Code = category.Code,
            Name = category.Name,
            Description = category.Description,
            Status = category.Status
        };
    }

    public static List<MasterCategoryDto> ToDto(this IEnumerable<MasterCategory> categories)
    {
        return categories.Select(c => c.ToDto()).ToList();
    }

    public static MasterCategory ToEntity(this CreateMasterCategoryRequest request, Guid? createdBy = null)
    {
        return new MasterCategory
        {
            Code = request.Code.ToUpper(),
            Name = request.Name,
            Description = request.Description,
            CreatedBy = createdBy
        };
    }

    public static void UpdateFromRequest(this MasterCategory category, UpdateMasterCategoryRequest request, Guid? updatedBy = null)
    {
        category.Code = request.Code.ToUpper();
        category.Name = request.Name;
        category.Description = request.Description;
        category.Status = request.Status;
        category.UpdatedBy = updatedBy;
    }
}
