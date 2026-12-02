using CinemaBooking.Application.Models.Users;

namespace CinemaBooking.Application.Services.Abstractions;

public interface IUsersApplicationService
{
    Task<IEnumerable<UserModel>> GetUsersAsync(CancellationToken cancellationToken);

    Task<UserModel?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken);
}
