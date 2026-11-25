namespace CinemaBooking.WebHost.Responses.Halls;

public record class HallShortResponse(Guid Id, string Name, int TotalSeats);
