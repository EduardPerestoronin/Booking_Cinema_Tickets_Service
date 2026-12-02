using CinemaBooking.ValueObjects.Base;
using CinemaBooking.ValueObjects.Validators;

namespace CinemaBooking.ValueObjects;

public class MovieDescription(string description) : ValueObject<string>(new MovieDescriptionValidator(), description);
