namespace CinemaBooking.Domain.Exceptions;

public class BookingNotInProgressException(Booking booking)
    : InvalidOperationException($"Booking {booking.Id} is not in progress (current status: {booking.Status}).")
{
    public Booking Booking => booking;
}
