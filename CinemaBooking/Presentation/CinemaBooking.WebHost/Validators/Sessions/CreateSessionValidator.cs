using CinemaBooking.WebHost.Requests.Sessions;
using CinemaBooking.WebHost.Validators.Base;
using FluentValidation;

namespace CinemaBooking.WebHost.Validators.Sessions;

public class CreateSessionValidator : AbstractValidator<CreateSessionRequest>
{
    public CreateSessionValidator()
    {
        RuleFor(session => session.AdministratorId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(session => session.MovieId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(session => session.HallId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(session => session.StartTime)
            .NotEmpty();
    }
}
