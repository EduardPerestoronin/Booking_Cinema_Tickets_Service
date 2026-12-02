using CinemaBooking.Application.Services.Exceptions;
using CinemaBooking.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.WebHost.Middlewares;

public class DomainExceptionHandler(ILogger<DomainExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            EntityNotFoundException => (StatusCodes.Status404NotFound, "Not found"),

            BookingNotBelongUserException => (StatusCodes.Status403Forbidden, "Booking belongs to another user"),

            SeatAlreadyBookedException
                or SessionTimeConflictException
                or BookingExpiredException
                or BookingNotInProgressException
                or EmptySeatsSelectionException
                or SeatNotInHallException
                or SessionAlreadyStartedException
                or SessionHasActiveBookingsException
                or SessionNotActiveException => (StatusCodes.Status409Conflict, "Business rule violation"),

            DbUpdateException => (StatusCodes.Status409Conflict, "Data was changed by another request, try again"),

            ArgumentException or FormatException => (StatusCodes.Status400BadRequest, "Invalid argument"),

            _ => (0, string.Empty)
        };

        if (statusCode == 0)
            return false;

        logger.LogInformation("Request failed with {StatusCode}: {Message}", statusCode, exception.Message);

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = exception.Message,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken);
        return true;
    }
}
