namespace StarterPackAPIV2.Models.DTOs;

public class GrantCategoryAccessRequest
{
    public Guid UserId { get; set; }
    public Guid CategoryId { get; set; }
}
