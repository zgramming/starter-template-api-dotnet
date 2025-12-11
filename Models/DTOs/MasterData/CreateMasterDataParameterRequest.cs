namespace StarterPackAPIV2.Models.DTOs;

public class CreateMasterDataParameterRequest
{
    public Guid MasterDataId { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Description { get; set; }
}
