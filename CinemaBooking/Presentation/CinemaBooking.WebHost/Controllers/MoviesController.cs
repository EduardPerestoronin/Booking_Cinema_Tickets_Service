using AutoMapper;
using CinemaBooking.Application.Models.Movies;
using CinemaBooking.Application.Services.Abstractions;
using CinemaBooking.WebHost.Requests.Movies;
using CinemaBooking.WebHost.Responses.Movies;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class MoviesController(IMoviesApplicationService moviesApplicationService, IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<MovieShortResponse>))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetMovies([FromQuery] Guid userId, CancellationToken cancellationToken)
    {
        var movies = await moviesApplicationService.GetMoviesAsync(userId, cancellationToken);
        return Ok(mapper.Map<IEnumerable<MovieShortResponse>>(movies));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(MovieDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetMovieById(Guid id, CancellationToken cancellationToken)
    {
        var movie = await moviesApplicationService.GetMovieByIdAsync(id, cancellationToken);
        if (movie is null)
            return NotFound($"Movie with id:{id} not found");
        return Ok(mapper.Map<MovieDetailedResponse>(movie));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(MovieDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> CreateMovie(CreateMovieRequest request, CancellationToken cancellationToken)
    {
        var movieInformation = mapper.Map<CreateMovieModel>(request);
        var createdMovie = await moviesApplicationService.CreateMovieAsync(movieInformation, cancellationToken);
        if (createdMovie is null)
            return BadRequest("Movie can not be created");

        var response = mapper.Map<MovieDetailedResponse>(createdMovie);
        return CreatedAtAction(nameof(GetMovieById), new { response.Id }, response);
    }
}
