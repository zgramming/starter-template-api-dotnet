using StarterPackAPIV2.Models.DTOs;

namespace StarterPackAPIV2.Services.Interfaces;

public interface IMasterDataService
{
    Task<PagedResponse<MasterDataDto>> GetAllAsync(PagedRequest request);
    Task<List<MasterDataDto>> GetByCategoryAsync(Guid categoryId);
    Task<MasterDataDto?> GetByIdAsync(Guid id);
    Task<MasterDataDto> CreateAsync(CreateMasterDataRequest request, Guid? createdBy);
    Task<MasterDataDto?> UpdateAsync(Guid id, UpdateMasterDataRequest request, Guid? updatedBy);
    Task<bool> DeleteAsync(Guid id, Guid? deletedBy);
    Task<bool> DeleteRangeAsync(List<Guid> ids, Guid? deletedBy);
    Task<bool> CodeExistsAsync(Guid categoryId, string code, Guid? excludeId = null);
}
