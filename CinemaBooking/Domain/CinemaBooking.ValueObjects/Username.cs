using CinemaBooking.ValueObjects.Base;
using CinemaBooking.ValueObjects.Validators;

namespace CinemaBooking.ValueObjects;

public class Username(string username) : ValueObject<string>(new UsernameValidator(), username);
