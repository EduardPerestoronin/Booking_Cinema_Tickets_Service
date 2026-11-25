namespace CinemaBooking.Application.Models.Sessions;

public record class UpdateSessionModel(
    Guid Id,
    Guid AdministratorId,
    DateTime StartTime);
