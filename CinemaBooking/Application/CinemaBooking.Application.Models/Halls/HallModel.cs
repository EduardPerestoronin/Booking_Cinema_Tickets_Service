using CinemaBooking.Application.Models.Base;
using CinemaBooking.Application.Models.Seats;

namespace CinemaBooking.Application.Models.Halls;

public record class HallModel(Guid Id, string Name, int TotalSeats) : IModel<Guid>
{
    public IEnumerable<SeatModel> Seats { get; init; } = [];
}
