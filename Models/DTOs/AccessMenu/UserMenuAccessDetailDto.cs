namespace StarterPackAPIV2.Models.DTOs;

public class UserMenuAccessDetailDto
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public Guid MenuId { get; set; }
    public string MenuCode { get; set; } = string.Empty;
    public string MenuName { get; set; } = string.Empty;
    public string? MenuRoute { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string ModuleName { get; set; } = string.Empty;
    public bool HasAccess { get; set; }
    public List<PermissionDetailDto> Permissions { get; set; } = new List<PermissionDetailDto>();
}
