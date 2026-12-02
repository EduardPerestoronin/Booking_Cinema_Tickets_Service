using CinemaBooking.Application.Models.Base;

namespace CinemaBooking.Application.Models.Sessions;

public record class CreateSessionModel(
    Guid AdministratorId,
    Guid MovieId,
    Guid HallId,
    DateTime StartTime) : ICreateModel;
