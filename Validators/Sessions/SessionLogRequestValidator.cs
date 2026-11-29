using FluentValidation;
using KryptonApi_EFCore.DTOs.Sessions;

namespace KryptonApi_EFCore.Validators.Sessions;

public class SessionLogRequestValidator : AbstractValidator<SessionLogRequest>
{
    public SessionLogRequestValidator()
    {
        RuleFor(x => x.ExerciseId).GreaterThan(0).WithMessage("A valid ExerciseId is required.");
        RuleFor(x => x.SetNumber).GreaterThan(0).WithMessage("SetNumber must be greater than 0.");

        RuleFor(x => x)
            .Must(x => x.Reps.HasValue || x.WeightKg.HasValue || x.DurationSeconds.HasValue)
            .WithMessage("At least one of Reps, WeightKg, or DurationSeconds must be provided.");
    }
}
