using CinemaBooking.WebHost.Responses.Seats;

namespace CinemaBooking.WebHost.Responses.Bookings;

public record class BookingDetailedResponse(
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
    IEnumerable<SeatResponse> Seats);
