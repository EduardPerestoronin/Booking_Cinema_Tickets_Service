using CinemaBooking.WebHost.Requests.Bookings;
using CinemaBooking.WebHost.Validators.Base;
using FluentValidation;

namespace CinemaBooking.WebHost.Validators.Bookings;

public class BookingSeatValidator : AbstractValidator<BookingSeatRequest>
{
    public BookingSeatValidator()
    {
        RuleFor(request => request.UserId)
            .SetValidator(new GuidPresentationValidator());

        RuleFor(request => request.SeatId)
            .SetValidator(new GuidPresentationValidator());
    }
}
