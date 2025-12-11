using StarterPackAPIV2.Models.DTOs;

namespace StarterPackAPIV2.Services.Interfaces;

public interface IParameterService
{
    Task<PagedResponse<ParameterDto>> GetAllAsync(PagedRequest request);
    Task<ParameterDto?> GetByIdAsync(Guid id);
    Task<ParameterDto?> GetByCodeAsync(string code);
    Task<ParameterDto> CreateAsync(CreateParameterRequest request, Guid? createdBy);
    Task<ParameterDto?> UpdateAsync(Guid id, UpdateParameterRequest request, Guid? updatedBy);
    Task<bool> DeleteAsync(Guid id, Guid? deletedBy);
    Task<bool> DeleteRangeAsync(List<Guid> ids, Guid? deletedBy);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
}
