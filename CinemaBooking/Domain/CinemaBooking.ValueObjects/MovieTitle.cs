using CinemaBooking.ValueObjects.Base;
using CinemaBooking.ValueObjects.Validators;

namespace CinemaBooking.ValueObjects;

public class MovieTitle(string title) : ValueObject<string>(new MovieTitleValidator(), title);
