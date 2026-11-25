namespace CinemaBooking.WebHost.Responses.Administrators;

public record class AdministratorDetailedResponse(Guid Id, string Name, string Email, DateTime CreatedAt);
