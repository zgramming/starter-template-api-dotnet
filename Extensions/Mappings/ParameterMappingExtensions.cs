using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Models.Entities;

namespace StarterPackAPIV2.Extensions.Mappings;

public static class ParameterMappingExtensions
{
    public static ParameterDto ToDto(this Parameter parameter)
    {
        return new ParameterDto
        {
            Id = parameter.Id,
            Code = parameter.Code,
            Name = parameter.Name,
            Value = parameter.Value,
            Description = parameter.Description,
            DataType = parameter.DataType,
            Status = parameter.Status
        };
    }

    public static List<ParameterDto> ToDto(this IEnumerable<Parameter> parameters)
    {
        return parameters.Select(p => p.ToDto()).ToList();
    }

    public static Parameter ToEntity(this CreateParameterRequest request, Guid? createdBy = null)
    {
        return new Parameter
        {
            Code = request.Code.ToUpper(),
            Name = request.Name,
            Value = request.Value,
            Description = request.Description,
            DataType = request.DataType,
            CreatedBy = createdBy
        };
    }

    public static void UpdateFromRequest(this Parameter parameter, UpdateParameterRequest request, Guid? updatedBy = null)
    {
        parameter.Code = request.Code.ToUpper();
        parameter.Name = request.Name;
        parameter.Value = request.Value;
        parameter.Description = request.Description;
        parameter.DataType = request.DataType;
        parameter.Status = request.Status;
        parameter.UpdatedBy = updatedBy;
    }
}
