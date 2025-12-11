using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Extensions.Mappings;

public static class MasterDataMappingExtensions
{
    public static MasterDataDto ToDto(this MasterData data)
    {
        return new MasterDataDto
        {
            Id = data.Id,
            CategoryId = data.CategoryId,
            CategoryName = data.Category?.Name ?? string.Empty,
            Code = data.Code,
            Name = data.Name,
            Description = data.Description,
            OrderIndex = data.OrderIndex,
            Status = data.Status,
            Parameters = data.Parameters?.Where(p => p.Status).Select(p => new MasterDataParameterDto
            {
                Id = p.Id,
                MasterDataId = p.MasterDataId,
                Key = p.Key,
                Value = p.Value,
                Description = p.Description,
                Status = p.Status
            }).ToList()
        };
    }

    public static List<MasterDataDto> ToDto(this IEnumerable<MasterData> dataList)
    {
        return dataList.Select(d => d.ToDto()).ToList();
    }

    public static MasterData ToEntity(this CreateMasterDataRequest request, Guid? createdBy = null)
    {
        return new MasterData
        {
            CategoryId = request.CategoryId,
            Code = request.Code.ToUpper(),
            Name = request.Name,
            Description = request.Description,
            OrderIndex = request.OrderIndex,
            CreatedBy = createdBy
        };
    }

    public static void UpdateFromRequest(this MasterData data, UpdateMasterDataRequest request, Guid? updatedBy = null)
    {
        data.CategoryId = request.CategoryId;
        data.Code = request.Code.ToUpper();
        data.Name = request.Name;
        data.Description = request.Description;
        data.OrderIndex = request.OrderIndex;
        data.Status = request.Status;
        data.UpdatedBy = updatedBy;
    }
}
