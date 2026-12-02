namespace CinemaBooking.WebHost.Requests.Bookings;

public record class BookingSeatRequest(Guid UserId, Guid SeatId);
