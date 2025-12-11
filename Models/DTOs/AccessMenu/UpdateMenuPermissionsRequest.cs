namespace StarterPackAPIV2.Models.DTOs;

public class UpdateMenuPermissionsRequest
{
    public List<string> PermissionCodes { get; set; } = new List<string>();
}
