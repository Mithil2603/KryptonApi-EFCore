using FluentValidation;
using KryptonApi_EFCore.DTOs.Sessions;

namespace KryptonApi_EFCore.Validators.Sessions;

public class StartSessionRequestValidator : AbstractValidator<StartSessionRequest>
{
    public StartSessionRequestValidator()
    {
        RuleFor(x => x.WorkoutId).GreaterThan(0).WithMessage("A valid WorkoutId is required.");
    }
}
