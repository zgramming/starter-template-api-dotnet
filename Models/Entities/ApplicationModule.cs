using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StarterPackAPIV2.Models.Entities;

public class ApplicationModule : BaseEntity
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

    [MaxLength(255)]
    public string? Route { get; set; }

    [MaxLength(100)]
    public string? Icon { get; set; }

    // Navigation properties
    public virtual ApplicationCategory Category { get; set; } = null!;
    public virtual ICollection<ApplicationMenu> ApplicationMenus { get; set; } = new List<ApplicationMenu>();
    public virtual ICollection<AccessModule> AccessModules { get; set; } = new List<AccessModule>();
}
