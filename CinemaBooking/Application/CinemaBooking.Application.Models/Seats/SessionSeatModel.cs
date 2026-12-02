using CinemaBooking.Application.Models.Base;

namespace CinemaBooking.Application.Models.Seats;

public record class SessionSeatModel(Guid Id, int Row, int Number, bool IsBooked) : IModel<Guid>;
