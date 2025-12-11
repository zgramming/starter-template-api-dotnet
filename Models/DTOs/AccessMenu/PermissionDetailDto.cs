namespace StarterPackAPIV2.Models.DTOs;

public class PermissionDetailDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsGranted { get; set; }
}
