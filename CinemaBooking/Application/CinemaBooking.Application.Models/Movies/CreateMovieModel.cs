using CinemaBooking.Application.Models.Base;

namespace CinemaBooking.Application.Models.Movies;

public record class CreateMovieModel(
    Guid AdministratorId,
    string Title,
    string Description,
    int Duration) : ICreateModel;
