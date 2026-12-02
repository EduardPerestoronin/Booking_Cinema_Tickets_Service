using CinemaBooking.Domain;
using CinemaBooking.Domain.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.EntityFramework.RepositoriesEF;

public class EfSessionRepository(ApplicationDbContext context)
    : EfRepository<Session, Guid>(context), ISessionRepository
{
    private readonly DbSet<Session> _sessions = context.Set<Session>();

    public override Task<Session?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _sessions
            .Include(s => s.Movie)
            .Include("Hall._seats")
            .Include("_bookings._seats")
            .AsSplitQuery()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public override async Task<IEnumerable<Session>> GetAllAsync(CancellationToken cancellationToken, bool asNoTracking = false)
        => await WithMovieAndHall(asNoTracking).ToListAsync(cancellationToken);

    public async Task<IEnumerable<Session>> GetByMovieIdAsync(Guid movieId, CancellationToken cancellationToken)
        => await WithMovieAndHall(false)
            .Where(s => s.Movie.Id == movieId)
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<Session>> GetByHallIdAsync(Guid hallId, CancellationToken cancellationToken)
        => await WithMovieAndHall(false)
            .Where(s => s.Hall.Id == hallId)
            .ToListAsync(cancellationToken);

    private IQueryable<Session> WithMovieAndHall(bool asNoTracking)
    {
        var query = _sessions
            .Include(s => s.Movie)
            .Include(s => s.Hall);

        return asNoTracking ? query.AsNoTracking() : query;
    }
}
