namespace StarterPackAPIV2.Models.DTOs;

public class UpdateParameterRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string DataType { get; set; } = "string";
    public bool Status { get; set; }
}
