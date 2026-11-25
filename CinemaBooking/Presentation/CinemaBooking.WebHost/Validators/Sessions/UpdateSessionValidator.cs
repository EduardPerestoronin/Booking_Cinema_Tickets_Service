using CinemaBooking.WebHost.Requests.Sessions;
using CinemaBooking.WebHost.Validators.Base;
using FluentValidation;

namespace CinemaBooking.WebHost.Validators.Sessions;

public class UpdateSessionValidator : AbstractValidator<UpdateSessionRequest>
{
    public UpdateSessionValidator()
    {
        RuleFor(session => session.AdministratorId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(session => session.StartTime)
            .NotEmpty();
    }
}
