using AutoMapper;
using CinemaBooking.Application.Services.Abstractions;
using CinemaBooking.WebHost.Responses.Halls;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class HallsController(IHallsApplicationService hallsApplicationService, IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<HallShortResponse>))]
    public async Task<IActionResult> GetHalls(CancellationToken cancellationToken)
    {
        var halls = await hallsApplicationService.GetHallsAsync(cancellationToken);
        return Ok(mapper.Map<IEnumerable<HallShortResponse>>(halls));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(HallDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetHallById(Guid id, CancellationToken cancellationToken)
    {
        var hall = await hallsApplicationService.GetHallByIdAsync(id, cancellationToken);
        if (hall is null)
            return NotFound($"Hall with id:{id} not found");
        return Ok(mapper.Map<HallDetailedResponse>(hall));
    }
}
