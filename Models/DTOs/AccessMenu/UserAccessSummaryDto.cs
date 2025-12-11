namespace StarterPackAPIV2.Models.DTOs;

public class UserAccessSummaryDto
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public List<AccessCategoryDto> Categories { get; set; } = new List<AccessCategoryDto>();
    public List<AccessModuleDto> Modules { get; set; } = new List<AccessModuleDto>();
    public List<AccessMenuDto> Menus { get; set; } = new List<AccessMenuDto>();
}
