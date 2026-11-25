using AutoMapper;
using CinemaBooking.Application.Services.Abstractions;
using CinemaBooking.WebHost.Responses.Bookings;
using CinemaBooking.WebHost.Responses.Users;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class UsersController(
    IUsersApplicationService usersApplicationService,
    IBookingsApplicationService bookingsApplicationService,
    IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<UserShortResponse>))]
    public async Task<IActionResult> GetUsers(CancellationToken cancellationToken)
    {
        var users = await usersApplicationService.GetUsersAsync(cancellationToken);
        return Ok(mapper.Map<IEnumerable<UserShortResponse>>(users));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetUserById(Guid id, CancellationToken cancellationToken)
    {
        var user = await usersApplicationService.GetUserByIdAsync(id, cancellationToken);
        if (user is null)
            return NotFound($"User with id:{id} not found");
        return Ok(mapper.Map<UserDetailedResponse>(user));
    }

    [HttpGet("{id:guid}/bookings")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<BookingDetailedResponse>))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetUserBookings(Guid id, CancellationToken cancellationToken)
    {
        var bookings = await bookingsApplicationService.GetUserBookingsAsync(id, cancellationToken);
        return Ok(mapper.Map<IEnumerable<BookingDetailedResponse>>(bookings));
    }
}
