namespace CinemaBooking.WebHost.Requests.Movies;

public record class CreateMovieRequest(Guid AdministratorId, string Title, string Description, int Duration);
