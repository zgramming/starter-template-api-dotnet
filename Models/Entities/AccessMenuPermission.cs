using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StarterPackAPIV2.Models.Entities;

public class AccessMenuPermission : BaseEntity
{
    [Required]
    [ForeignKey(nameof(AccessMenu))]
    public Guid AccessMenuId { get; set; }

    [Required]
    [ForeignKey(nameof(PermissionType))]
    public Guid PermissionTypeId { get; set; }

    // Navigation properties
    public virtual AccessMenu AccessMenu { get; set; } = null!;
    public virtual PermissionType PermissionType { get; set; } = null!;
}
