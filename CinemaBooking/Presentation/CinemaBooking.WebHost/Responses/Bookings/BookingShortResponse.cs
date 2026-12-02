namespace CinemaBooking.WebHost.Responses.Bookings;

public record class BookingShortResponse(Guid Id, string MovieTitle, DateTime SessionStartTime, string Status);
