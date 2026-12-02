using CinemaBooking.Domain;
using CinemaBooking.Domain.Repositories.Abstractions;
using CinemaBooking.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.EntityFramework.RepositoriesEF;

public class EfUserRepository(ApplicationDbContext context)
    : EfRepository<User, Guid>(context), IUserRepository
{
    private readonly DbSet<User> _users = context.Set<User>();

    public override Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => _users.Include("_bookings")
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<User?> GetUserByEmailAsync(Email email, CancellationToken cancellationToken)
        => _users.Include("_bookings")
            .FirstOrDefaultAsync(u => u.Email.Equals(email), cancellationToken);
}
