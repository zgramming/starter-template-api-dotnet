namespace StarterPackAPIV2.Models.DTOs;

public class UserDetailDto
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public Guid RoleId { get; set; }
    public string RoleCode { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public DateTime? LastLogin { get; set; }
    public bool Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
