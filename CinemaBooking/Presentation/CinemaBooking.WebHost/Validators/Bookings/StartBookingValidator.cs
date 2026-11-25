using CinemaBooking.WebHost.Requests.Bookings;
using CinemaBooking.WebHost.Validators.Base;
using FluentValidation;

namespace CinemaBooking.WebHost.Validators.Bookings;

public class StartBookingValidator : AbstractValidator<StartBookingRequest>
{
    public StartBookingValidator()
    {
        RuleFor(booking => booking.UserId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(booking => booking.SessionId)
            .SetValidator(new GuidPresentationValidator());
    }
}
