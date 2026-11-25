namespace CinemaBooking.WebHost.Responses.Sessions;

public record class SessionShortResponse(Guid Id, string MovieTitle, string HallName, DateTime StartTime, DateTime EndTime);
