using CinemaBooking.Domain.Base;
using CinemaBooking.Domain.Exceptions;
using CinemaBooking.ValueObjects;

namespace CinemaBooking.Domain;

public class Administrator : Entity<Guid>
{
    public Username Name { get; private set; } = default!;
    public Email Email { get; private set; } = default!;
    public DateTime CreatedAt { get; }

    protected Administrator() { }

    public Administrator(Username name, Email email, DateTime createdAt)
        : this(Guid.NewGuid(), name, email, createdAt) { }

    public Administrator(Guid id, Username name, Email email, DateTime createdAt)
        : base(id)
    {
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
        Email = email ?? throw new ArgumentNullValueException(nameof(email));
        CreatedAt = createdAt;
    }

    public Movie AddMovie(MovieTitle title, MovieDescription description, Duration duration)
    {
        if (title == null) throw new ArgumentNullValueException(nameof(title));
        if (description == null) throw new ArgumentNullValueException(nameof(description));
        if (duration == null) throw new ArgumentNullValueException(nameof(duration));

        return new Movie(title, description, duration, DateTime.UtcNow, this);
    }

    public Session AddSession(Movie movie, Hall hall, DateTime startTime, IEnumerable<Session> hallSessions)
    {
        if (movie == null) throw new ArgumentNullValueException(nameof(movie));
        if (hall == null) throw new ArgumentNullValueException(nameof(hall));
        if (hallSessions == null) throw new ArgumentNullValueException(nameof(hallSessions));

        if (startTime <= DateTime.UtcNow)
            throw new InvalidSessionTimeException(startTime);

        var session = new Session(movie, hall, startTime, this);
        EnsureNoTimeConflict(session, hallSessions);
        return session;
    }

    public bool UpdateSession(Session session, DateTime newStartTime, IEnumerable<Session> hallSessions)
    {
        if (session == null) throw new ArgumentNullValueException(nameof(session));
        if (hallSessions == null) throw new ArgumentNullValueException(nameof(hallSessions));

        EnsureSessionCanBeChanged(session);

        if (newStartTime <= DateTime.UtcNow)
            throw new InvalidSessionTimeException(newStartTime);

        if (session.StartTime == newStartTime) return false;

        var newEndTime = newStartTime.AddMinutes(session.Movie.Duration.Value);
        var conflict = hallSessions
            .Where(s => s != session)
            .FirstOrDefault(s => s.OverlapsWith(session.Hall, newStartTime, newEndTime));
        if (conflict is not null)
            throw new SessionTimeConflictException(conflict, newStartTime, newEndTime);

        return session.ChangeStartTime(newStartTime);
    }

    public void DeleteSession(Session session)
    {
        if (session == null) throw new ArgumentNullValueException(nameof(session));

        EnsureSessionCanBeChanged(session);

        session.Cancel();
    }

    public IReadOnlyCollection<Booking> ViewBookings(IEnumerable<Booking> allBookings, Session? session = null)
    {
        if (allBookings == null) throw new ArgumentNullValueException(nameof(allBookings));

        var bookings = session is null
            ? allBookings
            : allBookings.Where(b => b.Session == session);

        return bookings
            .OrderByDescending(b => b.CreatedAt)
            .ToList()
            .AsReadOnly();
    }

    private static void EnsureSessionCanBeChanged(Session session)
    {
        if (session.Status != Enums.SessionStatus.Active)
            throw new SessionNotActiveException(session);

        if (session.StartTime <= DateTime.UtcNow)
            throw new SessionAlreadyStartedException(session);

        if (session.HasActiveBookings())
            throw new SessionHasActiveBookingsException(session);
    }

    private static void EnsureNoTimeConflict(Session newSession, IEnumerable<Session> hallSessions)
    {
        var conflict = hallSessions
            .Where(s => s != newSession)
            .FirstOrDefault(s => s.OverlapsWith(newSession.Hall, newSession.StartTime, newSession.EndTime));

        if (conflict is not null)
            throw new SessionTimeConflictException(conflict, newSession.StartTime, newSession.EndTime);
    }
}
