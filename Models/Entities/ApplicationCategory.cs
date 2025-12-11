using System.ComponentModel.DataAnnotations;

namespace StarterPackAPIV2.Models.Entities;

public class ApplicationCategory : BaseEntity
{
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
    public virtual ICollection<ApplicationModule> ApplicationModules { get; set; } = new List<ApplicationModule>();
    public virtual ICollection<ApplicationMenu> ApplicationMenus { get; set; } = new List<ApplicationMenu>();
    public virtual ICollection<AccessCategory> AccessCategories { get; set; } = new List<AccessCategory>();
}
