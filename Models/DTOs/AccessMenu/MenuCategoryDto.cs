namespace StarterPackAPIV2.Models.DTOs;

public class MenuCategoryDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Route { get; set; }
    public string? Icon { get; set; }
    public int OrderIndex { get; set; }
    public List<MenuModuleDto> Modules { get; set; } = new List<MenuModuleDto>();
}
