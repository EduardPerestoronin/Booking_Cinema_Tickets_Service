using CinemaBooking.Application.Models.Halls;

namespace CinemaBooking.Application.Services.Abstractions;

public interface IHallsApplicationService
{
    Task<IEnumerable<HallModel>> GetHallsAsync(CancellationToken cancellationToken);

    Task<HallModel?> GetHallByIdAsync(Guid id, CancellationToken cancellationToken);
}
