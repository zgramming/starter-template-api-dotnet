namespace StarterPackAPIV2.Models.DTOs;

public class UpdateMasterCategoryRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Status { get; set; }
}
