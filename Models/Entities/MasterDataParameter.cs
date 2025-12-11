using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StarterPackAPIV2.Models.Entities;

public class MasterDataParameter : BaseEntity
{
    [Required]
    [ForeignKey(nameof(MasterData))]
    public Guid MasterDataId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Key { get; set; } = string.Empty;

    [Required]
    public string Value { get; set; } = string.Empty;

    public string? Description { get; set; }

    // Navigation properties
    public virtual MasterData MasterData { get; set; } = null!;
}
