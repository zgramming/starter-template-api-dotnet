using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StarterPackAPIV2.Models.Entities;

public class MasterData : BaseEntity
{
    [Required]
    [ForeignKey(nameof(Category))]
    public Guid CategoryId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int OrderIndex { get; set; } = 0;

    // Navigation properties
    public virtual MasterCategory Category { get; set; } = null!;
    public virtual ICollection<MasterDataParameter> Parameters { get; set; } = new List<MasterDataParameter>();
}
