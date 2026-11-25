namespace CinemaBooking.WebHost.Requests.Bookings;

public record class StartBookingRequest(Guid UserId, Guid SessionId);
