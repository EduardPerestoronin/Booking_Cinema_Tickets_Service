namespace CinemaBooking.WebHost.Responses.Users;

public record class UserDetailedResponse(Guid Id, string Name, string Email, DateTime CreatedAt);
