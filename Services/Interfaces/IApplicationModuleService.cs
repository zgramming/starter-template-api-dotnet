using StarterPackAPIV2.Models.DTOs;

namespace StarterPackAPIV2.Services.Interfaces;

public interface IApplicationModuleService
{
    Task<PagedResponse<ApplicationModuleDto>> GetAllAsync(PagedRequest request);
    Task<List<ApplicationModuleDto>> GetByCategoryAsync(Guid categoryId);
    Task<ApplicationModuleDto?> GetByIdAsync(Guid id);
    Task<ApplicationModuleDto?> GetByCodeAsync(string code);
    Task<ApplicationModuleDto> CreateAsync(CreateApplicationModuleRequest request, Guid? createdBy);
    Task<ApplicationModuleDto?> UpdateAsync(Guid id, UpdateApplicationModuleRequest request, Guid? updatedBy);
    Task<bool> DeleteAsync(Guid id, Guid? deletedBy);
    Task<bool> DeleteRangeAsync(List<Guid> ids, Guid? deletedBy);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
}
