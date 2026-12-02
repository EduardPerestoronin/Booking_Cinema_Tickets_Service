using CinemaBooking.ValueObjects.Base;
using CinemaBooking.ValueObjects.Validators;

namespace CinemaBooking.ValueObjects;

public class SeatNumber(int number) : ValueObject<int>(new SeatPositionValidator(), number);
