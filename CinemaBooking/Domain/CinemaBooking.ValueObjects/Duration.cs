using CinemaBooking.ValueObjects.Base;
using CinemaBooking.ValueObjects.Validators;

namespace CinemaBooking.ValueObjects;

public class Duration(int minutes) : ValueObject<int>(new DurationValidator(), minutes);
