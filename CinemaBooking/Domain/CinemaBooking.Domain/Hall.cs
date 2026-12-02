using CinemaBooking.Domain.Base;
using CinemaBooking.Domain.Exceptions;
using CinemaBooking.ValueObjects;

namespace CinemaBooking.Domain;

public class Hall : Entity<Guid>
{
    private readonly ICollection<Seat> _seats = [];

    public HallName Name { get; private set; } = default!;
    public SeatsCapacity TotalSeats { get; private set; } = default!;
    public IReadOnlyCollection<Seat> Seats => _seats.ToList().AsReadOnly();

    protected Hall() { }

    public Hall(HallName name, SeatsCapacity totalSeats, int seatsPerRow)
        : this(Guid.NewGuid(), name, totalSeats, seatsPerRow) { }

    public Hall(Guid id, HallName name, SeatsCapacity totalSeats, int seatsPerRow)
        : base(id)
    {
        Name = name ?? throw new ArgumentNullValueException(nameof(name));
        TotalSeats = totalSeats ?? throw new ArgumentNullValueException(nameof(totalSeats));

        foreach (var seat in GenerateSeats(totalSeats, seatsPerRow))
        {
            seat.AttachToHall(this);
            _seats.Add(seat);
        }
    }

    private static List<Seat> GenerateSeats(SeatsCapacity totalSeats, int seatsPerRow)
    {
        if (seatsPerRow <= 0)
            throw new ArgumentOutOfRangeException(nameof(seatsPerRow), seatsPerRow, "Seats per row must be positive.");

        var total = totalSeats.Value;
        var rows = (int)Math.Ceiling((double)total / seatsPerRow);
        var seats = new List<Seat>(total);

        for (int row = 1; row <= rows; row++)
        {
            int seatsInThisRow = row == rows
                ? total - (rows - 1) * seatsPerRow
                : seatsPerRow;

            for (int number = 1; number <= seatsInThisRow; number++)
                seats.Add(new Seat(new RowNumber(row), new SeatNumber(number)));
        }

        return seats;
    }
}
