using FluentValidation;
using StarterPackAPIV2.Models.DTOs;

namespace StarterPackAPIV2.Validators;

public class CreateApplicationModuleRequestValidator : AbstractValidator<CreateApplicationModuleRequest>
{
    public CreateApplicationModuleRequestValidator()
    {
        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("CategoryId is required");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Code is required")
            .MaximumLength(20).WithMessage("Code must not exceed 20 characters")
            .Matches(@"^[A-Z0-9_]+$").WithMessage("Code must contain only uppercase letters, numbers, and underscores");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.Route)
            .MaximumLength(200).WithMessage("Route must not exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.Route));

        RuleFor(x => x.Icon)
            .MaximumLength(50).WithMessage("Icon must not exceed 50 characters")
            .When(x => !string.IsNullOrEmpty(x.Icon));

        RuleFor(x => x.OrderIndex)
            .GreaterThanOrEqualTo(0).WithMessage("OrderIndex must be greater than or equal to 0");
    }
}

public class UpdateApplicationModuleRequestValidator : AbstractValidator<UpdateApplicationModuleRequest>
{
    public UpdateApplicationModuleRequestValidator()
    {
        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("CategoryId is required");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Code is required")
            .MaximumLength(20).WithMessage("Code must not exceed 20 characters")
            .Matches(@"^[A-Z0-9_]+$").WithMessage("Code must contain only uppercase letters, numbers, and underscores");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description must not exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.Route)
            .MaximumLength(200).WithMessage("Route must not exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.Route));

        RuleFor(x => x.Icon)
            .MaximumLength(50).WithMessage("Icon must not exceed 50 characters")
            .When(x => !string.IsNullOrEmpty(x.Icon));

        RuleFor(x => x.OrderIndex)
            .GreaterThanOrEqualTo(0).WithMessage("OrderIndex must be greater than or equal to 0");
    }
}
