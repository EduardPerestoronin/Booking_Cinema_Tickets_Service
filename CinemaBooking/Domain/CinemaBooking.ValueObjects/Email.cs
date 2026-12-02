using CinemaBooking.ValueObjects.Base;
using CinemaBooking.ValueObjects.Validators;

namespace CinemaBooking.ValueObjects;

public class Email(string email) : ValueObject<string>(new EmailValidator(), email);
