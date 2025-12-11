namespace StarterPackAPIV2.Models.DTOs;

public class ApplicationMenuDto
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public Guid ModuleId { get; set; }
    public string ModuleName { get; set; } = string.Empty;
    public Guid? ParentId { get; set; }
    public string? ParentName { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int OrderIndex { get; set; }
    public string? Route { get; set; }
    public string? Icon { get; set; }
    public bool Status { get; set; }
    public List<ApplicationMenuDto>? Submenus { get; set; }
}
