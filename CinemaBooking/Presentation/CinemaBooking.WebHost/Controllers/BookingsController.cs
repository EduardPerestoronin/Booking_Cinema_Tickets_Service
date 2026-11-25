using AutoMapper;
using CinemaBooking.Application.Models.Bookings;
using CinemaBooking.Application.Services.Abstractions;
using CinemaBooking.WebHost.Requests.Bookings;
using CinemaBooking.WebHost.Responses.Bookings;
using Microsoft.AspNetCore.Mvc;

namespace CinemaBooking.WebHost.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class BookingsController(IBookingsApplicationService bookingsApplicationService, IMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<BookingDetailedResponse>))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> GetBookings([FromQuery] Guid administratorId, [FromQuery] Guid? sessionId, CancellationToken cancellationToken)
    {
        var bookings = await bookingsApplicationService.GetBookingsForAdministratorAsync(administratorId, sessionId, cancellationToken);
        return Ok(mapper.Map<IEnumerable<BookingDetailedResponse>>(bookings));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BookingDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
    public async Task<IActionResult> GetBookingById(Guid id, CancellationToken cancellationToken)
    {
        var booking = await bookingsApplicationService.GetBookingByIdAsync(id, cancellationToken);
        if (booking is null)
            return NotFound($"Booking with id:{id} not found");
        return Ok(mapper.Map<BookingDetailedResponse>(booking));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(BookingDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> StartBooking(StartBookingRequest request, CancellationToken cancellationToken)
    {
        var bookingInformation = mapper.Map<StartBookingModel>(request);
        var createdBooking = await bookingsApplicationService.StartBookingAsync(bookingInformation, cancellationToken);
        if (createdBooking is null)
            return BadRequest("Booking can not be created");

        var response = mapper.Map<BookingDetailedResponse>(createdBooking);
        return CreatedAtAction(nameof(GetBookingById), new { response.Id }, response);
    }

    [HttpPost("{id:guid}/seats")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BookingDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> AddSeat(Guid id, BookingSeatRequest request, CancellationToken cancellationToken)
    {
        var booking = await bookingsApplicationService.AddSeatAsync(
            new BookingSeatModel(id, request.UserId, request.SeatId), cancellationToken);
        return Ok(mapper.Map<BookingDetailedResponse>(booking));
    }

    [HttpDelete("{id:guid}/seats/{seatId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BookingDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> RemoveSeat(Guid id, Guid seatId, [FromQuery] Guid userId, CancellationToken cancellationToken)
    {
        var booking = await bookingsApplicationService.RemoveSeatAsync(
            new BookingSeatModel(id, userId, seatId), cancellationToken);
        return Ok(mapper.Map<BookingDetailedResponse>(booking));
    }

    [HttpPost("{id:guid}/complete")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BookingDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> CompleteBooking(Guid id, BookingActionRequest request, CancellationToken cancellationToken)
    {
        var booking = await bookingsApplicationService.CompleteBookingAsync(id, request.UserId, cancellationToken);
        return Ok(mapper.Map<BookingDetailedResponse>(booking));
    }

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(BookingDetailedResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ValidationProblemDetails))]
    [ProducesResponseType(StatusCodes.Status403Forbidden, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails))]
    public async Task<IActionResult> CancelBooking(Guid id, BookingActionRequest request, CancellationToken cancellationToken)
    {
        var booking = await bookingsApplicationService.CancelBookingAsync(id, request.UserId, cancellationToken);
        return Ok(mapper.Map<BookingDetailedResponse>(booking));
    }
}
