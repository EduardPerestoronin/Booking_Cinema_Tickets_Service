using CinemaBooking.Application.Models.Base;

namespace CinemaBooking.Application.Models.Sessions;

public record class SessionModel(
    Guid Id,
    Guid MovieId,
    string MovieTitle,
    Guid HallId,
    string HallName,
    DateTime StartTime,
    DateTime EndTime,
    string Status) : IModel<Guid>;
