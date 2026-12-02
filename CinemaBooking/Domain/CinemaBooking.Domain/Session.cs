using CinemaBooking.Domain.Base;
using CinemaBooking.Domain.Enums;
using CinemaBooking.Domain.Exceptions;

namespace CinemaBooking.Domain;

public class Session : Entity<Guid>
{
    private readonly ICollection<Booking> _bookings = [];

    public Movie Movie { get; } = default!;
    public Hall Hall { get; } = default!;
    public DateTime StartTime { get; private set; }
    public SessionStatus Status { get; private set; }
    public Administrator Creator { get; } = default!;

    public DateTime EndTime => StartTime.AddMinutes(Movie.Duration.Value);

    public IReadOnlyCollection<Booking> Bookings => _bookings.ToList().AsReadOnly();

    protected Session() { }

    public Session(Movie movie, Hall hall, DateTime startTime, Administrator creator)
        : this(Guid.NewGuid(), movie, hall, startTime, SessionStatus.Active, creator) { }

    protected Session(Guid id, Movie movie, Hall hall, DateTime startTime, SessionStatus status, Administrator creator)
        : base(id)
    {
        Movie = movie ?? throw new ArgumentNullValueException(nameof(movie));
        Hall = hall ?? throw new ArgumentNullValueException(nameof(hall));
        Creator = creator ?? throw new ArgumentNullValueException(nameof(creator));
        StartTime = startTime;
        Status = status;
    }

    public bool IsOpenForBooking()
        => Status == SessionStatus.Active && StartTime > DateTime.UtcNow;

    internal bool HasActiveBookings()
        => _bookings.Any(b => b.IsActive());

    internal IReadOnlyCollection<Seat> GetAvailableSeats()
    {
        var bookedSeats = _bookings
            .Where(b => b.IsActive())
            .SelectMany(b => b.Seats)
            .ToHashSet();

        return Hall.Seats
            .Where(s => !bookedSeats.Contains(s))
            .ToList()
            .AsReadOnly();
    }

    internal bool OverlapsWith(Hall hall, DateTime start, DateTime end)
        => Status == SessionStatus.Active
        && Hall == hall
        && StartTime < end
        && start < EndTime;

    internal bool ChangeStartTime(DateTime newStartTime)
    {
        if (StartTime == newStartTime) return false;
        StartTime = newStartTime;
        return true;
    }

    internal void Cancel()
    {
        Status = SessionStatus.Cancelled;
    }

    internal void RegisterBooking(Booking booking)
    {
        if (booking == null) throw new ArgumentNullValueException(nameof(booking));
        if (!IsOpenForBooking())
            throw new SessionNotActiveException(this);
        if (!_bookings.Contains(booking))
            _bookings.Add(booking);
    }
}
