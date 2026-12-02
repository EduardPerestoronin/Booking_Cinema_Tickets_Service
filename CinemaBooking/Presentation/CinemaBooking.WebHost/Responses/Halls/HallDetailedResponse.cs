using CinemaBooking.WebHost.Responses.Seats;

namespace CinemaBooking.WebHost.Responses.Halls;

public record class HallDetailedResponse(Guid Id, string Name, int TotalSeats, IEnumerable<SeatResponse> Seats);
