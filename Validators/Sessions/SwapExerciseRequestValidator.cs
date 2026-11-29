using FluentValidation;
using KryptonApi_EFCore.DTOs.Sessions;

namespace KryptonApi_EFCore.Validators.Sessions;

public class SwapExerciseRequestValidator : AbstractValidator<SwapExerciseRequest>
{
    public SwapExerciseRequestValidator()
    {
        RuleFor(x => x.OriginalExerciseId).GreaterThan(0).WithMessage("A valid OriginalExerciseId is required.");
        RuleFor(x => x.NewExerciseId).GreaterThan(0).WithMessage("A valid NewExerciseId is required.");

        RuleFor(x => x)
            .Must(x => x.OriginalExerciseId != x.NewExerciseId)
            .WithMessage("NewExerciseId must be different from OriginalExerciseId.");
    }
}
