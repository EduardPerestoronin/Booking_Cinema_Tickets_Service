using CinemaBooking.Domain.Base;
using CinemaBooking.Domain.Enums;
using CinemaBooking.Domain.Exceptions;

namespace CinemaBooking.Domain;

public class Booking : Entity<Guid>
{
    public const int HOLD_MINUTES = 10;

    private readonly ICollection<Seat> _seats = [];

    public User User { get; } = default!;
    public Session Session { get; } = default!;
    public IReadOnlyCollection<Seat> Seats => _seats.ToList().AsReadOnly();
    public DateTime CreatedAt { get; }
    public DateTime ExpiresAt { get; }
    public BookingStatus Status { get; private set; }

    protected Booking() { }

    public Booking(User user, Session session)
        : this(Guid.NewGuid(), user, session, DateTime.UtcNow, BookingStatus.InProgress)
    {
        session.RegisterBooking(this);
    }

    protected Booking(Guid id, User user, Session session, DateTime createdAt, BookingStatus status)
        : base(id)
    {
        User = user ?? throw new ArgumentNullValueException(nameof(user));
        Session = session ?? throw new ArgumentNullValueException(nameof(session));
        CreatedAt = createdAt;
        ExpiresAt = createdAt.AddMinutes(HOLD_MINUTES);
        Status = status;
    }

    public bool IsActive()
        => Status == BookingStatus.Confirmed
        || (Status == BookingStatus.InProgress && !IsHoldTimeOver());

    public bool Expire()
    {
        if (Status != BookingStatus.InProgress || !IsHoldTimeOver())
            return false;

        Status = BookingStatus.Expired;
        return true;
    }

    public void AddSeat(Seat seat)
    {
        if (seat == null) throw new ArgumentNullValueException(nameof(seat));

        EnsureCanBeChanged();

        if (seat.Hall != Session.Hall)
            throw new SeatNotInHallException(seat, Session.Hall);

        if (_seats.Contains(seat)) return;

        if (!IsSeatFreeForThisBooking(seat))
            throw new SeatAlreadyBookedException(Session, seat);

        _seats.Add(seat);
    }

    public bool RemoveSeat(Seat seat)
    {
        if (seat == null) throw new ArgumentNullValueException(nameof(seat));

        EnsureCanBeChanged();

        return _seats.Remove(seat);
    }

    public void Complete()
    {
        EnsureCanBeChanged();

        if (_seats.Count == 0)
            throw new EmptySeatsSelectionException(this);

        foreach (var seat in _seats)
        {
            if (!IsSeatFreeForThisBooking(seat))
                throw new SeatAlreadyBookedException(Session, seat);
        }

        Status = BookingStatus.Confirmed;
    }

    public void Cancel(User user)
    {
        if (user == null) throw new ArgumentNullValueException(nameof(user));

        if (User != user)
            throw new BookingNotBelongUserException(this, user);

        if (Status == BookingStatus.Cancelled) return;

        if (Status == BookingStatus.Expired || (Status == BookingStatus.InProgress && IsHoldTimeOver()))
            throw new BookingExpiredException(this);

        if (Session.StartTime <= DateTime.UtcNow)
            throw new SessionAlreadyStartedException(Session);

        Status = BookingStatus.Cancelled;
    }

    private bool IsHoldTimeOver() => DateTime.UtcNow >= ExpiresAt;

    private void EnsureCanBeChanged()
    {
        if (Status == BookingStatus.Expired || (Status == BookingStatus.InProgress && IsHoldTimeOver()))
            throw new BookingExpiredException(this);

        if (Status != BookingStatus.InProgress)
            throw new BookingNotInProgressException(this);

        if (Session.Status != SessionStatus.Active)
            throw new SessionNotActiveException(Session);

        if (Session.StartTime <= DateTime.UtcNow)
            throw new SessionAlreadyStartedException(Session);
    }

    private bool IsSeatFreeForThisBooking(Seat seat)
        => !Session.Bookings
            .Where(b => b != this && b.IsActive())
            .SelectMany(b => b.Seats)
            .Any(s => s == seat);
}
