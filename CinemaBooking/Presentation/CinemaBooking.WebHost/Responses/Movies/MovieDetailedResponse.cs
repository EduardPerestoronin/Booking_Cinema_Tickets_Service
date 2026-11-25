namespace CinemaBooking.WebHost.Responses.Movies;

public record class MovieDetailedResponse(
    Guid Id,
    string Title,
    string Description,
    int Duration,
    DateTime CreatedAt,
    Guid AdministratorId);
