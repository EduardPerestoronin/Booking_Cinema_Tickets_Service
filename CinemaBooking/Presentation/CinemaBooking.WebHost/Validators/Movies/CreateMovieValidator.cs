using CinemaBooking.WebHost.Requests.Movies;
using CinemaBooking.WebHost.Validators.Base;
using FluentValidation;

namespace CinemaBooking.WebHost.Validators.Movies;

public class CreateMovieValidator : AbstractValidator<CreateMovieRequest>
{
    public CreateMovieValidator()
    {
        RuleFor(movie => movie.AdministratorId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(movie => movie.Title)
            .SetValidator(new MovieTitlePresentationValidator());

        RuleFor(movie => movie.Description)
            .SetValidator(new MovieDescriptionPresentationValidator());

        RuleFor(movie => movie.Duration)
            .SetValidator(new DurationPresentationValidator());
    }
}
