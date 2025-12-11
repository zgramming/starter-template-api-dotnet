namespace StarterPackAPIV2.Models.DTOs;

public class GrantModuleAccessRequest
{
    public Guid UserId { get; set; }
    public Guid ModuleId { get; set; }
}
