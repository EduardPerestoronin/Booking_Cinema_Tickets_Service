using AutoMapper;
using CinemaBooking.Application.Models.Halls;
using CinemaBooking.Application.Services.Abstractions;
using CinemaBooking.Domain.Repositories.Abstractions;

namespace CinemaBooking.Application.Services;

public class HallsApplicationService(IHallRepository hallRepository, IMapper mapper) : IHallsApplicationService
{
    public async Task<IEnumerable<HallModel>> GetHallsAsync(CancellationToken cancellationToken = default)
        => (await hallRepository.GetAllAsync(cancellationToken, true))
            .Select(mapper.Map<HallModel>);

    public async Task<HallModel?> GetHallByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var hall = await hallRepository.GetByIdAsync(id, cancellationToken);
        return hall is null ? null : mapper.Map<HallModel>(hall);
    }
}
