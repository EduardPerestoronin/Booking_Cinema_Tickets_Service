using CinemaBooking.Application.Models.Base;
using CinemaBooking.Application.Models.Seats;

namespace CinemaBooking.Application.Models.Bookings;

public record class BookingModel(
    Guid Id,
    Guid UserId,
    string UserName,
    Guid SessionId,
    string MovieTitle,
    string HallName,
    DateTime SessionStartTime,
    DateTime CreatedAt,
    DateTime ExpiresAt,
    string Status,
    IEnumerable<SeatModel> Seats) : IModel<Guid>;
