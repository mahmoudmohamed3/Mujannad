using FluentValidation;

namespace Mujannad.Api.Validators;

public class BatchRequestValidator : AbstractValidator<BatchRequest>
{
    public BatchRequestValidator()
    {
        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Batch date is required.")
            .Must(BeValidBatchDate)
            .WithMessage("Batch date must be the first day of January, April, July, or October.");
    }

    private static bool BeValidBatchDate(DateOnly date)
    {
        return date.Day == 1 && date.Month is 1 or 4 or 7 or 10;
    }
}

