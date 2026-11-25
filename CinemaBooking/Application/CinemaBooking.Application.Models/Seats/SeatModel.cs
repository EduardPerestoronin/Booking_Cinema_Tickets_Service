using CinemaBooking.Application.Models.Base;

namespace CinemaBooking.Application.Models.Seats;

public record class SeatModel(Guid Id, int Row, int Number) : IModel<Guid>;
