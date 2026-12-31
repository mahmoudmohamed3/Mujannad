using FluentValidation;

namespace Mujannad.Api.Validators;

public class DepartementRequestValidator : AbstractValidator<DepartementRequest>
{
    public DepartementRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Departement name is required.")
            .MaximumLength(200).WithMessage("Departement name must not exceed 200 characters.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Departement type must be Internal (1) or External (2).");
    }
}
