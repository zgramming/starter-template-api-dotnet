using StarterPackAPIV2.Models.DTOs;

namespace StarterPackAPIV2.Services.Interfaces;

public interface IApplicationMenuService
{
    Task<PagedResponse<ApplicationMenuDto>> GetAllAsync(PagedRequest request);
    Task<List<ApplicationMenuDto>> GetByModuleAsync(Guid moduleId);
    Task<ApplicationMenuDto?> GetByIdAsync(Guid id);
    Task<ApplicationMenuDto?> GetByCodeAsync(string code);
    Task<ApplicationMenuDto> CreateAsync(CreateApplicationMenuRequest request, Guid? createdBy);
    Task<ApplicationMenuDto?> UpdateAsync(Guid id, UpdateApplicationMenuRequest request, Guid? updatedBy);
    Task<bool> DeleteAsync(Guid id, Guid? deletedBy);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
}
