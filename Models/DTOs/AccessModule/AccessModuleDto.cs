namespace StarterPackAPIV2.Models.DTOs;

public class AccessModuleDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public Guid ModuleId { get; set; }
    public string ModuleName { get; set; } = string.Empty;
    public bool Status { get; set; }
}
