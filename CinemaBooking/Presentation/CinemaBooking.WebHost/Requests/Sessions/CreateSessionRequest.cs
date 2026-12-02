namespace CinemaBooking.WebHost.Requests.Sessions;

public record class CreateSessionRequest(Guid AdministratorId, Guid MovieId, Guid HallId, DateTime StartTime);
