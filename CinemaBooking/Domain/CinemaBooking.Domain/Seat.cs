using CinemaBooking.Domain.Base;
using CinemaBooking.Domain.Exceptions;
using CinemaBooking.ValueObjects;

namespace CinemaBooking.Domain;

public class Seat : Entity<Guid>
{
    public Hall Hall { get; private set; } = default!;
    public RowNumber Row { get; } = default!;
    public SeatNumber Number { get; } = default!;

    protected Seat() { }

    public Seat(RowNumber row, SeatNumber number)
        : this(Guid.NewGuid(), row, number) { }

    protected Seat(Guid id, RowNumber row, SeatNumber number)
        : base(id)
    {
        Row = row ?? throw new ArgumentNullValueException(nameof(row));
        Number = number ?? throw new ArgumentNullValueException(nameof(number));
    }

    internal void AttachToHall(Hall hall)
    {
        if (hall == null) throw new ArgumentNullValueException(nameof(hall));
        Hall = hall;
    }
}
