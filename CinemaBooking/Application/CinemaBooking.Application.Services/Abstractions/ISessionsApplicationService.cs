using CinemaBooking.Application.Models.Seats;
using CinemaBooking.Application.Models.Sessions;

namespace CinemaBooking.Application.Services.Abstractions;

public interface ISessionsApplicationService
{
    Task<IEnumerable<SessionModel>> GetScheduleAsync(Guid userId, Guid movieId, CancellationToken cancellationToken);

    Task<SessionModel?> GetSessionByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IEnumerable<SessionSeatModel>> GetSessionSeatsAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken);

    Task<SessionModel?> CreateSessionAsync(CreateSessionModel sessionInformation, CancellationToken cancellationToken);

    Task<SessionModel> UpdateSessionAsync(UpdateSessionModel sessionInformation, CancellationToken cancellationToken);

    Task<SessionModel> DeleteSessionAsync(Guid sessionId, Guid administratorId, CancellationToken cancellationToken);
}
