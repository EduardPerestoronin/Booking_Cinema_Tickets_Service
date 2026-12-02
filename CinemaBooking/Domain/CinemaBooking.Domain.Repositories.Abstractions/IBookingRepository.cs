using CinemaBooking.Domain.Repositories.Abstractions.Base;

namespace CinemaBooking.Domain.Repositories.Abstractions;

public interface IBookingRepository : IRepository<Booking, Guid>
{
    Task<IEnumerable<Booking>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<IEnumerable<Booking>> GetBySessionIdAsync(Guid sessionId, CancellationToken cancellationToken);

    Task<IEnumerable<Booking>> GetOverdueInProgressAsync(DateTime utcNow, CancellationToken cancellationToken);
}
