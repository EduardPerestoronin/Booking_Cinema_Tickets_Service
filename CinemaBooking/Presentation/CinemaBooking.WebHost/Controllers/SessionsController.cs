using AutoMapper;
using CinemaBooking.Application.Models.Sessions;
using CinemaBooking.Application.Services.Abstractions;
using CinemaBooking.WebHost.Requests.Sessions;
using CinemaBooking.WebHost.Responses.Seats;
using CinemaBooking.WebHost.Responses.Sessions;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class SessionsController(ISessionsApplicationService sessionsApplicationService, IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<SessionShortResponse>))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetSchedule([FromQuery] Guid userId, [FromQuery] Guid movieId, CancellationToken cancellationToken)
    {
        var sessions = await sessionsApplicationService.GetScheduleAsync(userId, movieId, cancellationToken);
        return Ok(mapper.Map<IEnumerable<SessionShortResponse>>(sessions));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SessionDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetSessionById(Guid id, CancellationToken cancellationToken)
    {
        var session = await sessionsApplicationService.GetSessionByIdAsync(id, cancellationToken);
        if (session is null)
            return NotFound($"Session with id:{id} not found");
        return Ok(mapper.Map<SessionDetailedResponse>(session));
    }

    [HttpGet("{id:guid}/seats")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<SessionSeatResponse>))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetSessionSeats(Guid id, [FromQuery] Guid userId, CancellationToken cancellationToken)
    {
        var seats = await sessionsApplicationService.GetSessionSeatsAsync(userId, id, cancellationToken);
        return Ok(mapper.Map<IEnumerable<SessionSeatResponse>>(seats));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(SessionDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> CreateSession(CreateSessionRequest request, CancellationToken cancellationToken)
    {
        var sessionInformation = mapper.Map<CreateSessionModel>(request);
        var createdSession = await sessionsApplicationService.CreateSessionAsync(sessionInformation, cancellationToken);
        if (createdSession is null)
            return BadRequest("Session can not be created");

        var response = mapper.Map<SessionDetailedResponse>(createdSession);
        return CreatedAtAction(nameof(GetSessionById), new { response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SessionDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> UpdateSession(Guid id, UpdateSessionRequest request, CancellationToken cancellationToken)
    {
        var session = await sessionsApplicationService.UpdateSessionAsync(
            new UpdateSessionModel(id, request.AdministratorId, request.StartTime), cancellationToken);
        return Ok(mapper.Map<SessionDetailedResponse>(session));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SessionDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> DeleteSession(Guid id, [FromQuery] Guid administratorId, CancellationToken cancellationToken)
    {
        var session = await sessionsApplicationService.DeleteSessionAsync(id, administratorId, cancellationToken);
        return Ok(mapper.Map<SessionDetailedResponse>(session));
    }
}
