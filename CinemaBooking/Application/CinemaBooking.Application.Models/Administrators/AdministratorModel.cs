using CinemaBooking.Application.Models.Base;

namespace CinemaBooking.Application.Models.Administrators;

public record class AdministratorModel(Guid Id, string Name, string Email, DateTime CreatedAt) : IModel<Guid>;
