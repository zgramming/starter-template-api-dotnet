using StarterPackAPIV2.Models.DTOs;

namespace StarterPackAPIV2.Services.Interfaces;

public interface IApplicationCategoryService
{
    Task<PagedResponse<ApplicationCategoryDto>> GetAllAsync(PagedRequest request);
    Task<ApplicationCategoryDto?> GetByIdAsync(Guid id);
    Task<ApplicationCategoryDto?> GetByCodeAsync(string code);
    Task<ApplicationCategoryDto> CreateAsync(CreateApplicationCategoryRequest request, Guid? createdBy);
    Task<ApplicationCategoryDto?> UpdateAsync(Guid id, UpdateApplicationCategoryRequest request, Guid? updatedBy);
    Task<bool> DeleteAsync(Guid id, Guid? deletedBy);
    Task<bool> DeleteRangeAsync(List<Guid> ids, Guid? deletedBy);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
}
