using CinemaBooking.ValueObjects.Validators;
using FluentValidation;

namespace CinemaBooking.WebHost.Validators.Base;

public class MovieTitlePresentationValidator : AbstractValidator<string>
{
    public MovieTitlePresentationValidator()
    {
        RuleFor(x => x)
            .NotEmpty()
            .MinimumLength(MovieTitleValidator.MIN_LENGTH)
            .MaximumLength(MovieTitleValidator.MAX_LENGTH);
    }
}
