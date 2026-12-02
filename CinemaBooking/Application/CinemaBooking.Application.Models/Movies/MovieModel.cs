using CinemaBooking.Application.Models.Base;

namespace CinemaBooking.Application.Models.Movies;

public record class MovieModel(
    Guid Id,
    string Title,
    string Description,
    int Duration,
    DateTime CreatedAt,
    Guid AdministratorId) : IModel<Guid>;
