namespace CinemaBooking.WebHost.Requests.Sessions;

public record class UpdateSessionRequest(Guid AdministratorId, DateTime StartTime);
