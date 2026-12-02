using AutoMapper;
using CinemaBooking.Application.Models.Seats;
using CinemaBooking.Application.Models.Sessions;
using CinemaBooking.Application.Services.Abstractions;
using CinemaBooking.Application.Services.Helpers;
using CinemaBooking.Domain.Repositories.Abstractions;

namespace CinemaBooking.Application.Services;

public class SessionsApplicationService(
    ISessionRepository sessionRepository,
    IMovieRepository movieRepository,
    IHallRepository hallRepository,
    IUserRepository userRepository,
    IAdministratorRepository administratorRepository,
    IMapper mapper) : ISessionsApplicationService
{
    public async Task<IEnumerable<SessionModel>> GetScheduleAsync(Guid userId, Guid movieId, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetRequiredAsync(userId, cancellationToken);
        var movie = await movieRepository.GetRequiredAsync(movieId, cancellationToken);
        var sessions = await sessionRepository.GetByMovieIdAsync(movieId, cancellationToken);

        return user.ViewSchedule(movie, sessions).Select(mapper.Map<SessionModel>);
    }

    public async Task<SessionModel?> GetSessionByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var session = await sessionRepository.GetByIdAsync(id, cancellationToken);
        return session is null ? null : mapper.Map<SessionModel>(session);
    }

    public async Task<IEnumerable<SessionSeatModel>> GetSessionSeatsAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetRequiredAsync(userId, cancellationToken);
        var session = await sessionRepository.GetRequiredAsync(sessionId, cancellationToken);

        var availableSeats = user.ViewSeats(session).ToHashSet();

        return session.Hall.Seats
            .OrderBy(s => s.Row.Value)
            .ThenBy(s => s.Number.Value)
            .Select(s => new SessionSeatModel(s.Id, s.Row.Value, s.Number.Value, IsBooked: !availableSeats.Contains(s)))
            .ToList();
    }

    public async Task<SessionModel?> CreateSessionAsync(CreateSessionModel sessionInformation, CancellationToken cancellationToken = default)
    {
        var administrator = await administratorRepository.GetRequiredAsync(sessionInformation.AdministratorId, cancellationToken);
        var movie = await movieRepository.GetRequiredAsync(sessionInformation.MovieId, cancellationToken);
        var hall = await hallRepository.GetRequiredAsync(sessionInformation.HallId, cancellationToken);
        var hallSessions = await sessionRepository.GetByHallIdAsync(hall.Id, cancellationToken);

        var session = administrator.AddSession(movie, hall, sessionInformation.StartTime.ToUtc(), hallSessions);

        var createdSession = await sessionRepository.AddAsync(session, cancellationToken);
        return createdSession is null ? null : mapper.Map<SessionModel>(createdSession);
    }

    public async Task<SessionModel> UpdateSessionAsync(UpdateSessionModel sessionInformation, CancellationToken cancellationToken = default)
    {
        var administrator = await administratorRepository.GetRequiredAsync(sessionInformation.AdministratorId, cancellationToken);
        var session = await sessionRepository.GetRequiredAsync(sessionInformation.Id, cancellationToken);
        var hallSessions = await sessionRepository.GetByHallIdAsync(session.Hall.Id, cancellationToken);

        if (administrator.UpdateSession(session, sessionInformation.StartTime.ToUtc(), hallSessions))
            await sessionRepository.UpdateAsync(session, cancellationToken);

        return mapper.Map<SessionModel>(session);
    }

    public async Task<SessionModel> DeleteSessionAsync(Guid sessionId, Guid administratorId, CancellationToken cancellationToken = default)
    {
        var administrator = await administratorRepository.GetRequiredAsync(administratorId, cancellationToken);
        var session = await sessionRepository.GetRequiredAsync(sessionId, cancellationToken);

        administrator.DeleteSession(session);
        await sessionRepository.UpdateAsync(session, cancellationToken);

        return mapper.Map<SessionModel>(session);
    }
}
