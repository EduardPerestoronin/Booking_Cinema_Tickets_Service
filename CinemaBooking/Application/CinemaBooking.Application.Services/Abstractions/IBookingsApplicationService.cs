using CinemaBooking.Application.Models.Bookings;

namespace CinemaBooking.Application.Services.Abstractions;

public interface IBookingsApplicationService
{
    Task<BookingModel?> GetBookingByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IEnumerable<BookingModel>> GetUserBookingsAsync(Guid userId, CancellationToken cancellationToken);

    Task<IEnumerable<BookingModel>> GetBookingsForAdministratorAsync(Guid administratorId, Guid? sessionId, CancellationToken cancellationToken);

    Task<BookingModel?> StartBookingAsync(StartBookingModel bookingInformation, CancellationToken cancellationToken);

    Task<BookingModel> AddSeatAsync(BookingSeatModel bookingSeat, CancellationToken cancellationToken);

    Task<BookingModel> RemoveSeatAsync(BookingSeatModel bookingSeat, CancellationToken cancellationToken);

    Task<BookingModel> CompleteBookingAsync(Guid bookingId, Guid userId, CancellationToken cancellationToken);

    Task<BookingModel> CancelBookingAsync(Guid bookingId, Guid userId, CancellationToken cancellationToken);

    Task<int> ExpireOverdueBookingsAsync(CancellationToken cancellationToken);
}
