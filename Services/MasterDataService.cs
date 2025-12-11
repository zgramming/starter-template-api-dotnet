using StarterPackAPIV2.Extensions.Mappings;
using StarterPackAPIV2.Models.DTOs;
using StarterPackAPIV2.Models.Common;
using StarterPackAPIV2.Models.Entities;
using StarterPackAPIV2.Repositories.Interfaces;
using StarterPackAPIV2.Services.Interfaces;

namespace StarterPackAPIV2.Services;

public class MasterDataService(IMasterDataRepository repository) : IMasterDataService
{
    private readonly IMasterDataRepository _repository = repository;

    public async Task<PagedResponse<MasterDataDto>> GetAllAsync(PagedRequest request)
    {
        var result = await _repository.GetPagedAsync(
            pageNumber: request.PageNumber,
            pageSize: request.PageSize,
            filter: m => m.Status,
            orderBy: request.SortBy switch
            {
                "code" => q => request.SortDescending ? q.OrderByDescending(m => m.Code) : q.OrderBy(m => m.Code),
                "name" => q => request.SortDescending ? q.OrderByDescending(m => m.Name) : q.OrderBy(m => m.Name),
                _ => q => q.OrderBy(m => m.OrderIndex).ThenBy(m => m.Name)
            },
            m => m.Category // Include Category for projection
        );

        var dtos = result.Items.Select(m => m.ToDto()).ToList();

        return new PagedResponse<MasterDataDto>
        {
            Data = dtos,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalRecords = result.TotalCount,
            TotalPages = result.TotalPages
        };
    }

    public async Task<List<MasterDataDto>> GetByCategoryAsync(Guid categoryId)
    {
        var masterData = await _repository.GetByCategoryAsync(categoryId);
        return masterData.Select(m => m.ToDto()).ToList();
    }

    public async Task<MasterDataDto?> GetByIdAsync(Guid id)
    {
        var masterData = await _repository.GetWithParametersAsync(id);
        if (masterData == null) return null;

        return masterData.ToDto();
    }

    public async Task<MasterDataDto> CreateAsync(CreateMasterDataRequest request, Guid? createdBy)
    {
        var masterData = request.ToEntity(createdBy);

        await _repository.AddAsync(masterData);

        return masterData.ToDto();
    }

    public async Task<MasterDataDto?> UpdateAsync(Guid id, UpdateMasterDataRequest request, Guid? updatedBy)
    {
        var masterData = await _repository.GetByIdAsync(id);
        if (masterData == null) return null;

        masterData.UpdateFromRequest(request, updatedBy);

        await _repository.UpdateAsync(masterData);

        return masterData.ToDto();
    }

    public async Task<bool> DeleteAsync(Guid id, Guid? deletedBy)
    {
        var masterData = await _repository.GetByIdAsync(id);
        if (masterData == null) return false;

        masterData.UpdatedBy = deletedBy;
        await _repository.DeleteAsync(id);
        return true;
    }

    public async Task<bool> DeleteRangeAsync(List<Guid> ids, Guid? deletedBy)
    {
        if (ids == null || !ids.Any()) return false;

        await _repository.DeleteRangeAsync(ids);
        return true;
    }

    public async Task<bool> CodeExistsAsync(Guid categoryId, string code, Guid? excludeId = null)
    {
        return await _repository.CodeExistsAsync(categoryId, code, excludeId);
    }
}
