using CinemaBooking.ValueObjects.Validators;
using FluentValidation;

namespace CinemaBooking.WebHost.Validators.Base;

public class MovieDescriptionPresentationValidator : AbstractValidator<string>
{
    public MovieDescriptionPresentationValidator()
    {
        RuleFor(x => x)
            .NotEmpty()
            .MaximumLength(MovieDescriptionValidator.MAX_LENGTH);
    }
}
