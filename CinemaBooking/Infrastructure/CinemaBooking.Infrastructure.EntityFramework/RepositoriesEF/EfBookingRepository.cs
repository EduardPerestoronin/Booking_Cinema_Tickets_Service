using CinemaBooking.Domain;
using CinemaBooking.Domain.Enums;
using CinemaBooking.Domain.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.EntityFramework.RepositoriesEF;

public class EfBookingRepository(ApplicationDbContext context)
    : EfRepository<Booking, Guid>(context), IBookingRepository
{
    private readonly DbSet<Booking> _bookings = context.Set<Booking>();

    public override Task<Booking?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _bookings
            .Include(b => b.User)
            .Include(b => b.Session).ThenInclude(s => s.Movie)
            .Include("Session.Hall._seats")
            .Include("Session._bookings._seats")
            .Include("_seats")
            .AsSplitQuery()
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public override async Task<IEnumerable<Booking>> GetAllAsync(CancellationToken cancellationToken, bool asNoTracking = false)
        => await WithDetails(asNoTracking).ToListAsync(cancellationToken);

    public async Task<IEnumerable<Booking>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        => await WithDetails(false)
            .Where(b => b.User.Id == userId)
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<Booking>> GetBySessionIdAsync(Guid sessionId, CancellationToken cancellationToken)
        => await WithDetails(false)
            .Where(b => b.Session.Id == sessionId)
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<Booking>> GetOverdueInProgressAsync(DateTime utcNow, CancellationToken cancellationToken)
        => await _bookings
            .Where(b => b.Status == BookingStatus.InProgress && b.ExpiresAt <= utcNow)
            .ToListAsync(cancellationToken);

    private IQueryable<Booking> WithDetails(bool asNoTracking)
    {
        var query = _bookings
            .Include(b => b.User)
            .Include(b => b.Session).ThenInclude(s => s.Movie)
            .Include(b => b.Session).ThenInclude(s => s.Hall)
            .Include("_seats")
            .AsSplitQuery();

        return asNoTracking ? query.AsNoTracking() : query;
    }
}
