using CinemaBooking.ValueObjects.Base;
using CinemaBooking.ValueObjects.Validators;

namespace CinemaBooking.ValueObjects;

public class RowNumber(int row) : ValueObject<int>(new SeatPositionValidator(), row);
