namespace CinemaBooking.WebHost.Responses.Movies;

public record class MovieShortResponse(Guid Id, string Title, int Duration);
