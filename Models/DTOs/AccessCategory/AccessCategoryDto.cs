namespace StarterPackAPIV2.Models.DTOs;

public class AccessCategoryDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public bool Status { get; set; }
}
