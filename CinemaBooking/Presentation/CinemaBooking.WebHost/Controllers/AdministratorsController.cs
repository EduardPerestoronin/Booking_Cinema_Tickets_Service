using AutoMapper;
using CinemaBooking.Application.Services.Abstractions;
using CinemaBooking.WebHost.Responses.Administrators;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class AdministratorsController(IAdministratorsApplicationService administratorsApplicationService, IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<AdministratorShortResponse>))]
    public async Task<IActionResult> GetAdministrators(CancellationToken cancellationToken)
    {
        var administrators = await administratorsApplicationService.GetAdministratorsAsync(cancellationToken);
        return Ok(mapper.Map<IEnumerable<AdministratorShortResponse>>(administrators));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AdministratorDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetAdministratorById(Guid id, CancellationToken cancellationToken)
    {
        var administrator = await administratorsApplicationService.GetAdministratorByIdAsync(id, cancellationToken);
        if (administrator is null)
            return NotFound($"Administrator with id:{id} not found");
        return Ok(mapper.Map<AdministratorDetailedResponse>(administrator));
    }
}
