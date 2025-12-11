using System.ComponentModel.DataAnnotations;

namespace StarterPackAPIV2.Models.Entities;

public class Parameter : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Value { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required]
    [MaxLength(20)]
    public string DataType { get; set; } = "string"; // string, int, boolean, json
}
