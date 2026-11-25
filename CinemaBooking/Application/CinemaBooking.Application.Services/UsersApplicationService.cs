using AutoMapper;
using CinemaBooking.Application.Models.Users;
using CinemaBooking.Application.Services.Abstractions;
using CinemaBooking.Domain.Repositories.Abstractions;

namespace CinemaBooking.Application.Services;

public class UsersApplicationService(IUserRepository userRepository, IMapper mapper) : IUsersApplicationService
{
    public async Task<IEnumerable<UserModel>> GetUsersAsync(CancellationToken cancellationToken = default)
        => (await userRepository.GetAllAsync(cancellationToken, true))
            .Select(mapper.Map<UserModel>);

    public async Task<UserModel?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(id, cancellationToken);
        return user is null ? null : mapper.Map<UserModel>(user);
    }
}
