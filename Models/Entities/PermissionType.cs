using System.ComponentModel.DataAnnotations;

namespace StarterPackAPIV2.Models.Entities;

public class PermissionType : BaseEntity
{
    [Required]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty; // VIEW, ADD, EDIT, DELETE, etc.

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    // Navigation properties
    public virtual ICollection<AccessMenuPermission> AccessMenuPermissions { get; set; } = new List<AccessMenuPermission>();
}
