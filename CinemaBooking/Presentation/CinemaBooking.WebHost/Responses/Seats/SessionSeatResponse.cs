namespace CinemaBooking.WebHost.Responses.Seats;

public record class SessionSeatResponse(Guid Id, int Row, int Number, bool IsBooked);
