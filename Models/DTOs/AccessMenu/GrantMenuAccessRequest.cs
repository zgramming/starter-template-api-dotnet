namespace StarterPackAPIV2.Models.DTOs;

public class GrantMenuAccessRequest
{
    public Guid UserId { get; set; }
    public Guid MenuId { get; set; }
    public List<string> PermissionCodes { get; set; } = new List<string>();
}
