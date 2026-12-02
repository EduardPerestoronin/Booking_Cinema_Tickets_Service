using CinemaBooking.Application.Models.Administrators;

namespace CinemaBooking.Application.Services.Abstractions;

public interface IAdministratorsApplicationService
{
    Task<IEnumerable<AdministratorModel>> GetAdministratorsAsync(CancellationToken cancellationToken);

    Task<AdministratorModel?> GetAdministratorByIdAsync(Guid id, CancellationToken cancellationToken);
}
