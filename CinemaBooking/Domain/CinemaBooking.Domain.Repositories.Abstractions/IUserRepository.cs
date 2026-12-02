using CinemaBooking.Domain.Repositories.Abstractions.Base;
using CinemaBooking.ValueObjects;

namespace CinemaBooking.Domain.Repositories.Abstractions;

public interface IUserRepository : IRepository<User, Guid>
{
    Task<User?> GetUserByEmailAsync(Email email, CancellationToken cancellationToken);
}
