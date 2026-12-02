using CinemaBooking.Domain;
using CinemaBooking.Domain.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.EntityFramework.RepositoriesEF;

public class EfHallRepository(ApplicationDbContext context)
    : EfRepository<Hall, Guid>(context), IHallRepository
{
    private readonly DbSet<Hall> _halls = context.Set<Hall>();

    public override Task<Hall?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _halls.Include("_seats")
            .FirstOrDefaultAsync(h => h.Id == id, cancellationToken);
}
