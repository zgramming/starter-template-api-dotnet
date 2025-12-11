using StarterPackAPIV2.Models.DTOs;

namespace StarterPackAPIV2.Services.Interfaces;

public interface IMasterCategoryService
{
    Task<PagedResponse<MasterCategoryDto>> GetAllAsync(PagedRequest request);
    Task<MasterCategoryDto?> GetByIdAsync(Guid id);
    Task<MasterCategoryDto?> GetByCodeAsync(string code);
    Task<MasterCategoryDto> CreateAsync(CreateMasterCategoryRequest request, Guid? createdBy);
    Task<MasterCategoryDto?> UpdateAsync(Guid id, UpdateMasterCategoryRequest request, Guid? updatedBy);
    Task<bool> DeleteAsync(Guid id, Guid? deletedBy);
    Task<bool> DeleteRangeAsync(List<Guid> ids, Guid? deletedBy);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
}
