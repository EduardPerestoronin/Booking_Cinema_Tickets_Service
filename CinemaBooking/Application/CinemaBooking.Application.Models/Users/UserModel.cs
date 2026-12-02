using CinemaBooking.Application.Models.Base;

namespace CinemaBooking.Application.Models.Users;

public record class UserModel(Guid Id, string Name, string Email, DateTime CreatedAt) : IModel<Guid>;
