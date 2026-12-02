using AutoMapper;
using CinemaBooking.Application.Models.Administrators;
using CinemaBooking.Application.Services.Abstractions;
using CinemaBooking.Domain.Repositories.Abstractions;

namespace CinemaBooking.Application.Services;

public class AdministratorsApplicationService(IAdministratorRepository administratorRepository, IMapper mapper)
    : IAdministratorsApplicationService
{
    public async Task<IEnumerable<AdministratorModel>> GetAdministratorsAsync(CancellationToken cancellationToken = default)
        => (await administratorRepository.GetAllAsync(cancellationToken, true))
            .Select(mapper.Map<AdministratorModel>);

    public async Task<AdministratorModel?> GetAdministratorByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var administrator = await administratorRepository.GetByIdAsync(id, cancellationToken);
        return administrator is null ? null : mapper.Map<AdministratorModel>(administrator);
    }
}
