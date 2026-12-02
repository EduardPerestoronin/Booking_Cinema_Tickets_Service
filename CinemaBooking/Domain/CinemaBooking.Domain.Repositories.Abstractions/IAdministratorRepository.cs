using CinemaBooking.Domain.Repositories.Abstractions.Base;
using CinemaBooking.ValueObjects;

namespace CinemaBooking.Domain.Repositories.Abstractions;

public interface IAdministratorRepository : IRepository<Administrator, Guid>
{
    Task<Administrator?> GetByEmailAsync(Email email, CancellationToken cancellationToken);
}
