using CinemaBooking.ValueObjects.Base;
using CinemaBooking.ValueObjects.Validators;

namespace CinemaBooking.ValueObjects;

public class HallName(string name) : ValueObject<string>(new HallNameValidator(), name);
