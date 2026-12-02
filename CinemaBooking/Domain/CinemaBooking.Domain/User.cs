using CinemaBooking.Domain.Base;
using CinemaBooking.Domain.Exceptions;
using CinemaBooking.ValueObjects;

namespace CinemaBooking.Domain;

public class User : Entity<Guid>
{
    private readonly ICollection<Booking> _bookings = [];

    public Username Name { get; private set; } = default!;
    public Email Email { get; private set; } = default!;
    public DateTime CreatedAt { get; }

    public IReadOnlyCollection<Booking> Bookings => _bookings.ToList().AsReadOnly();

    protected User() { }

    public User(Username name, Email email, DateTime createdAt)
        : this(Guid.NewGuid(), name, email, createdAt) { }

    public User(Guid id, Username name, Email email, DateTime createdAt)
        : base(id)
    {
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
        Email = email ?? throw new ArgumentNullValueException(nameof(email));
        CreatedAt = createdAt;
    }

    public IReadOnlyCollection<Movie> ViewMovies(IEnumerable<Movie> movies)
    {
        if (movies == null) throw new ArgumentNullValueException(nameof(movies));
        return movies
            .OrderBy(m => m.Title.Value)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyCollection<Session> ViewSchedule(Movie movie, IEnumerable<Session> allSessions)
    {
        if (movie == null) throw new ArgumentNullValueException(nameof(movie));
        if (allSessions == null) throw new ArgumentNullValueException(nameof(allSessions));

        return allSessions
            .Where(s => s.Movie == movie && s.IsOpenForBooking())
            .OrderBy(s => s.StartTime)
            .ToList()
            .AsReadOnly();
    }

    public Session SelectSession(Session session)
    {
        if (session == null) throw new ArgumentNullValueException(nameof(session));

        if (session.Status != Enums.SessionStatus.Active)
            throw new SessionNotActiveException(session);

        if (session.StartTime <= DateTime.UtcNow)
            throw new SessionAlreadyStartedException(session);

        return session;
    }

    public IReadOnlyCollection<Seat> ViewSeats(Session session)
        => SelectSession(session).GetAvailableSeats();

    public Booking StartBooking(Session session)
    {
        SelectSession(session);

        var booking = new Booking(this, session);
        _bookings.Add(booking);
        return booking;
    }

    public void AddSeatToBooking(Booking booking, Seat seat)
    {
        if (seat == null) throw new ArgumentNullValueException(nameof(seat));
        EnsureOwnBooking(booking);

        booking.AddSeat(seat);
    }

    public bool RemoveSeatFromBooking(Booking booking, Seat seat)
    {
        if (seat == null) throw new ArgumentNullValueException(nameof(seat));
        EnsureOwnBooking(booking);

        return booking.RemoveSeat(seat);
    }

    public void CompleteBooking(Booking booking)
    {
        EnsureOwnBooking(booking);

        booking.Complete();
    }

    public void CancelBooking(Booking booking)
    {
        if (booking == null) throw new ArgumentNullValueException(nameof(booking));
        booking.Cancel(this);
    }

    private void EnsureOwnBooking(Booking booking)
    {
        if (booking == null) throw new ArgumentNullValueException(nameof(booking));

        if (booking.User != this)
            throw new BookingNotBelongUserException(booking, this);
    }
}
