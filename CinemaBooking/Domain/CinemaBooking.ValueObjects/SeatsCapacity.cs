using CinemaBooking.ValueObjects.Base;
using CinemaBooking.ValueObjects.Validators;

namespace CinemaBooking.ValueObjects;

public class SeatsCapacity(int capacity) : ValueObject<int>(new SeatsCapacityValidator(), capacity);
