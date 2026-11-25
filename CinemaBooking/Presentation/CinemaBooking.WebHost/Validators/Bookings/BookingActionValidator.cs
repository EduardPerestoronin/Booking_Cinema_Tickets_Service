using CinemaBooking.WebHost.Requests.Bookings;
using CinemaBooking.WebHost.Validators.Base;
using FluentValidation;

namespace CinemaBooking.WebHost.Validators.Bookings;

public class BookingActionValidator : AbstractValidator<BookingActionRequest>
{
    public BookingActionValidator()
    {
        RuleFor(request => request.UserId)
            .SetValidator(new GuidPresentationValidator());
    }
}
