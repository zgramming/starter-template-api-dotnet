namespace StarterPackAPIV2.Models.DTOs;

public class CreateApplicationMenuRequest
{
    public Guid CategoryId { get; set; }
    public Guid ModuleId { get; set; }
    public Guid? ParentId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int OrderIndex { get; set; }
    public string? Route { get; set; }
    public string? Icon { get; set; }
}
