using CinemaBooking.Application.Models.Base;

namespace CinemaBooking.Application.Models.Bookings;

public record class StartBookingModel(Guid UserId, Guid SessionId) : ICreateModel;
