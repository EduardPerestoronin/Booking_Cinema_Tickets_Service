using AutoMapper;
using CinemaBooking.Application.Models.Movies;
using CinemaBooking.Application.Services.Abstractions;
using CinemaBooking.Application.Services.Helpers;
using CinemaBooking.Domain.Repositories.Abstractions;
using CinemaBooking.ValueObjects;

namespace CinemaBooking.Application.Services;

public class MoviesApplicationService(
    IMovieRepository movieRepository,
    IUserRepository userRepository,
    IAdministratorRepository administratorRepository,
    IMapper mapper) : IMoviesApplicationService
{
    public async Task<IEnumerable<MovieModel>> GetMoviesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetRequiredAsync(userId, cancellationToken);
        var movies = await movieRepository.GetAllAsync(cancellationToken);

        return user.ViewMovies(movies).Select(mapper.Map<MovieModel>);
    }

    public async Task<MovieModel?> GetMovieByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var movie = await movieRepository.GetByIdAsync(id, cancellationToken);
        return movie is null ? null : mapper.Map<MovieModel>(movie);
    }

    public async Task<MovieModel?> CreateMovieAsync(CreateMovieModel movieInformation, CancellationToken cancellationToken = default)
    {
        var administrator = await administratorRepository.GetRequiredAsync(movieInformation.AdministratorId, cancellationToken);

        var movie = administrator.AddMovie(
            new MovieTitle(movieInformation.Title),
            new MovieDescription(movieInformation.Description),
            new Duration(movieInformation.Duration));

        var createdMovie = await movieRepository.AddAsync(movie, cancellationToken);
        return createdMovie is null ? null : mapper.Map<MovieModel>(createdMovie);
    }
}
