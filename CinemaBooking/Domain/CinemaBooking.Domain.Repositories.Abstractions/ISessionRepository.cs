using CinemaBooking.Domain.Repositories.Abstractions.Base;

namespace CinemaBooking.Domain.Repositories.Abstractions;

public interface ISessionRepository : IRepository<Session, Guid>
{
    Task<IEnumerable<Session>> GetByMovieIdAsync(Guid movieId, CancellationToken cancellationToken);

    Task<IEnumerable<Session>> GetByHallIdAsync(Guid hallId, CancellationToken cancellationToken);
}
