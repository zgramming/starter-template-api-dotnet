using System.ComponentModel.DataAnnotations;

namespace StarterPackAPIV2.Models.Entities;

public class MasterCategory : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    // Navigation properties
    public virtual ICollection<MasterData> MasterData { get; set; } = new List<MasterData>();
}
