using CinemaBooking.Application.Models.Movies;

namespace CinemaBooking.Application.Services.Abstractions;

public interface IMoviesApplicationService
{
    Task<IEnumerable<MovieModel>> GetMoviesAsync(Guid userId, CancellationToken cancellationToken);

    Task<MovieModel?> GetMovieByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<MovieModel?> CreateMovieAsync(CreateMovieModel movieInformation, CancellationToken cancellationToken);
}
