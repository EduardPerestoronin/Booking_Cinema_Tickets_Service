using CinemaBooking.Domain;
using CinemaBooking.Domain.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.EntityFramework.RepositoriesEF;

public class EfMovieRepository(ApplicationDbContext context)
    : EfRepository<Movie, Guid>(context), IMovieRepository
{
    private readonly DbSet<Movie> _movies = context.Set<Movie>();

    public override Task<Movie?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _movies
            .Include(m => m.Creator)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

    public override async Task<IEnumerable<Movie>> GetAllAsync(CancellationToken cancellationToken, bool asNoTracking = false)
    {
        var query = _movies.Include(m => m.Creator);
        return await (asNoTracking ? query.AsNoTracking() : query).ToListAsync(cancellationToken);
    }
}
