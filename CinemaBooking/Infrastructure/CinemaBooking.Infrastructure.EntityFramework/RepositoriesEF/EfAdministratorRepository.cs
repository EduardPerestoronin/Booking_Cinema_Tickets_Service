using CinemaBooking.Domain;
using CinemaBooking.Domain.Repositories.Abstractions;
using CinemaBooking.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.EntityFramework.RepositoriesEF;

public class EfAdministratorRepository(ApplicationDbContext context)
    : EfRepository<Administrator, Guid>(context), IAdministratorRepository
{
    private readonly DbSet<Administrator> _administrators = context.Set<Administrator>();

    public Task<Administrator?> GetByEmailAsync(Email email, CancellationToken cancellationToken)
        => _administrators.FirstOrDefaultAsync(a => a.Email.Equals(email), cancellationToken);
}
