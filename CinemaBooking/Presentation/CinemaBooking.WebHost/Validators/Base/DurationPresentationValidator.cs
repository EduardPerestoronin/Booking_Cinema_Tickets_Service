using CinemaBooking.ValueObjects.Validators;
using FluentValidation;

namespace CinemaBooking.WebHost.Validators.Base;

public class DurationPresentationValidator : AbstractValidator<int>
{
    public DurationPresentationValidator()
    {
        RuleFor(x => x)
            .InclusiveBetween(DurationValidator.MIN_MINUTES, DurationValidator.MAX_MINUTES);
    }
}
