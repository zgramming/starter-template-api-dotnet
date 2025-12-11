using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StarterPackAPIV2.Models.Entities;

public class AccessModule : BaseEntity
{
    [Required]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [ForeignKey(nameof(Module))]
    public Guid ModuleId { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual ApplicationModule Module { get; set; } = null!;
}
