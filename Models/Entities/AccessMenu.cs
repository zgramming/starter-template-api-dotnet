using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StarterPackAPIV2.Models.Entities;

public class AccessMenu : BaseEntity
{
    [Required]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [ForeignKey(nameof(Menu))]
    public Guid MenuId { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual ApplicationMenu Menu { get; set; } = null!;
    public virtual ICollection<AccessMenuPermission> Permissions { get; set; } = new List<AccessMenuPermission>();
}
