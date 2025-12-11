using FluentValidation;
using StarterPackAPIV2.Models.DTOs;

namespace StarterPackAPIV2.Validators;

public class CreateParameterRequestValidator : AbstractValidator<CreateParameterRequest>
{
    public CreateParameterRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Code is required")
            .MaximumLength(50).WithMessage("Code must not exceed 50 characters")
            .Matches(@"^[A-Z0-9_\.]+$").WithMessage("Code must contain only uppercase letters, numbers, underscores, and dots");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters");

        RuleFor(x => x.Value)
            .NotEmpty().WithMessage("Value is required")
            .MaximumLength(500).WithMessage("Value must not exceed 500 characters");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.DataType)
            .NotEmpty().WithMessage("DataType is required")
            .MaximumLength(20).WithMessage("DataType must not exceed 20 characters")
            .Must(x => new[] { "string", "int", "bool", "decimal", "datetime", "json" }.Contains(x.ToLower()))
            .WithMessage("DataType must be one of: string, int, bool, decimal, datetime, json");
    }
}

public class UpdateParameterRequestValidator : AbstractValidator<UpdateParameterRequest>
{
    public UpdateParameterRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Code is required")
            .MaximumLength(50).WithMessage("Code must not exceed 50 characters")
            .Matches(@"^[A-Z0-9_\.]+$").WithMessage("Code must contain only uppercase letters, numbers, underscores, and dots");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters");

        RuleFor(x => x.Value)
            .NotEmpty().WithMessage("Value is required")
            .MaximumLength(500).WithMessage("Value must not exceed 500 characters");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.DataType)
            .NotEmpty().WithMessage("DataType is required")
            .MaximumLength(20).WithMessage("DataType must not exceed 20 characters")
            .Must(x => new[] { "string", "int", "bool", "decimal", "datetime", "json" }.Contains(x.ToLower()))
            .WithMessage("DataType must be one of: string, int, bool, decimal, datetime, json");
    }
}
