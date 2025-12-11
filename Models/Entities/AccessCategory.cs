using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StarterPackAPIV2.Models.Entities;

public class AccessCategory : BaseEntity
{
    [Required]
    [ForeignKey(nameof(User))]
    public Guid UserId { get; set; }

    [Required]
    [ForeignKey(nameof(Category))]
    public Guid CategoryId { get; set; }

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual ApplicationCategory Category { get; set; } = null!;
}
