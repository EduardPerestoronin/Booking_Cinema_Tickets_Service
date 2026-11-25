namespace CinemaBooking.WebHost.Responses.Sessions;

public record class SessionDetailedResponse(
    Guid Id,
    Guid MovieId,
    string MovieTitle,
    Guid HallId,
    string HallName,
    DateTime StartTime,
    DateTime EndTime,
    string Status);
