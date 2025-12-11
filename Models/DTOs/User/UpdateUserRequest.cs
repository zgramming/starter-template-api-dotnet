namespace StarterPackAPIV2.Models.DTOs;

public class UpdateUserRequest
{
    public string Email { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public Guid RoleId { get; set; }
    public bool Status { get; set; }
}
