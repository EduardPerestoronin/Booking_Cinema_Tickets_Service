namespace CinemaBooking.Domain.Exceptions;

public class EmptySeatsSelectionException(Booking booking)
    : InvalidOperationException($"Booking {booking.Id} has no seats selected. At least one seat must be selected to complete the booking.")
{
    public Booking Booking => booking;
}
