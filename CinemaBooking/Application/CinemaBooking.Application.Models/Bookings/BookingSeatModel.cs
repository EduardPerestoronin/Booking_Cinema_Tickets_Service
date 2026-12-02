namespace CinemaBooking.Application.Models.Bookings;

public record class BookingSeatModel(Guid BookingId, Guid UserId, Guid SeatId);
