namespace StarterPackAPIV2.Models.DTOs;

public class UpdateMasterDataParameterRequest
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Status { get; set; }
}
