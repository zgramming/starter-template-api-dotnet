namespace StarterPackAPIV2.Models.DTOs;

public class AccessMenuDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public Guid MenuId { get; set; }
    public string MenuName { get; set; } = string.Empty;
    public bool Status { get; set; }
    public List<string> Permissions { get; set; } = new List<string>();
}
