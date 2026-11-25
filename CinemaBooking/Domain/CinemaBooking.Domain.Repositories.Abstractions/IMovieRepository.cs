using CinemaBooking.Domain.Repositories.Abstractions.Base;

namespace CinemaBooking.Domain.Repositories.Abstractions;

public interface IMovieRepository : IRepository<Movie, Guid>
{
}
