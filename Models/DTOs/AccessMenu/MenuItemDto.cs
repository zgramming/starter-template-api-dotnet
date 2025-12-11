namespace StarterPackAPIV2.Models.DTOs;

public class MenuItemDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Route { get; set; }
    public string? Icon { get; set; }
    public int OrderIndex { get; set; }
    public List<string> Permissions { get; set; } = new List<string>();
    public List<MenuItemDto> Submenus { get; set; } = new List<MenuItemDto>();
}
