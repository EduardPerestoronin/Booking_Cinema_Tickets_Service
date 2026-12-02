using AutoMapper;
using CinemaBooking.Application.Models.Bookings;
using CinemaBooking.Application.Services.Abstractions;
using CinemaBooking.Application.Services.Exceptions;
using CinemaBooking.Application.Services.Helpers;
using CinemaBooking.Domain;
using CinemaBooking.Domain.Repositories.Abstractions;

namespace CinemaBooking.Application.Services;

public class BookingsApplicationService(
    IBookingRepository bookingRepository,
    ISessionRepository sessionRepository,
    IUserRepository userRepository,
    IAdministratorRepository administratorRepository,
    IMapper mapper) : IBookingsApplicationService
{
    public async Task<BookingModel?> GetBookingByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var booking = await bookingRepository.GetByIdAsync(id, cancellationToken);
        if (booking is null)
            return null;

        await ExpireIfOverdueAsync([booking], cancellationToken);
        return mapper.Map<BookingModel>(booking);
    }

    public async Task<IEnumerable<BookingModel>> GetUserBookingsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetRequiredAsync(userId, cancellationToken);

        var bookings = await bookingRepository.GetByUserIdAsync(userId, cancellationToken);
        await ExpireIfOverdueAsync(bookings, cancellationToken);

        return user.Bookings
            .OrderByDescending(b => b.CreatedAt)
            .Select(mapper.Map<BookingModel>)
            .ToList();
    }

    public async Task<IEnumerable<BookingModel>> GetBookingsForAdministratorAsync(Guid administratorId, Guid? sessionId, CancellationToken cancellationToken = default)
    {
        var administrator = await administratorRepository.GetRequiredAsync(administratorId, cancellationToken);

        Session? session = null;
        IEnumerable<Booking> bookings;
        if (sessionId is { } id)
        {
            session = await sessionRepository.GetRequiredAsync(id, cancellationToken);
            bookings = await bookingRepository.GetBySessionIdAsync(id, cancellationToken);
        }
        else
        {
            bookings = await bookingRepository.GetAllAsync(cancellationToken);
        }

        await ExpireIfOverdueAsync(bookings, cancellationToken);

        return administrator.ViewBookings(bookings, session)
            .Select(mapper.Map<BookingModel>)
            .ToList();
    }

    public async Task<BookingModel?> StartBookingAsync(StartBookingModel bookingInformation, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetRequiredAsync(bookingInformation.UserId, cancellationToken);
        var session = await sessionRepository.GetRequiredAsync(bookingInformation.SessionId, cancellationToken);

        var booking = user.StartBooking(session);

        var createdBooking = await bookingRepository.AddAsync(booking, cancellationToken);
        return createdBooking is null ? null : mapper.Map<BookingModel>(createdBooking);
    }

    public async Task<BookingModel> AddSeatAsync(BookingSeatModel bookingSeat, CancellationToken cancellationToken = default)
    {
        var (booking, user) = await GetUserBookingAsync(bookingSeat.BookingId, bookingSeat.UserId, cancellationToken);

        var seat = booking.Session.Hall.Seats.FirstOrDefault(s => s.Id == bookingSeat.SeatId)
            ?? throw new EntityNotFoundException(nameof(Seat), bookingSeat.SeatId);

        user.AddSeatToBooking(booking, seat);
        await bookingRepository.UpdateAsync(booking, cancellationToken);

        return mapper.Map<BookingModel>(booking);
    }

    public async Task<BookingModel> RemoveSeatAsync(BookingSeatModel bookingSeat, CancellationToken cancellationToken = default)
    {
        var (booking, user) = await GetUserBookingAsync(bookingSeat.BookingId, bookingSeat.UserId, cancellationToken);

        var seat = booking.Session.Hall.Seats.FirstOrDefault(s => s.Id == bookingSeat.SeatId)
            ?? throw new EntityNotFoundException(nameof(Seat), bookingSeat.SeatId);

        if (user.RemoveSeatFromBooking(booking, seat))
            await bookingRepository.UpdateAsync(booking, cancellationToken);

        return mapper.Map<BookingModel>(booking);
    }

    public async Task<BookingModel> CompleteBookingAsync(Guid bookingId, Guid userId, CancellationToken cancellationToken = default)
    {
        var (booking, user) = await GetUserBookingAsync(bookingId, userId, cancellationToken);

        user.CompleteBooking(booking);
        await bookingRepository.UpdateAsync(booking, cancellationToken);

        return mapper.Map<BookingModel>(booking);
    }

    public async Task<BookingModel> CancelBookingAsync(Guid bookingId, Guid userId, CancellationToken cancellationToken = default)
    {
        var (booking, user) = await GetUserBookingAsync(bookingId, userId, cancellationToken);

        user.CancelBooking(booking);
        await bookingRepository.UpdateAsync(booking, cancellationToken);

        return mapper.Map<BookingModel>(booking);
    }

    public async Task<int> ExpireOverdueBookingsAsync(CancellationToken cancellationToken = default)
    {
        var overdue = await bookingRepository.GetOverdueInProgressAsync(DateTime.UtcNow, cancellationToken);
        return await ExpireIfOverdueAsync(overdue, cancellationToken);
    }

    private async Task<(Booking Booking, User User)> GetUserBookingAsync(Guid bookingId, Guid userId, CancellationToken cancellationToken)
    {
        var booking = await bookingRepository.GetRequiredAsync(bookingId, cancellationToken);
        var user = await userRepository.GetRequiredAsync(userId, cancellationToken);

        await ExpireIfOverdueAsync([booking], cancellationToken);
        return (booking, user);
    }

    private async Task<int> ExpireIfOverdueAsync(IEnumerable<Booking> bookings, CancellationToken cancellationToken)
    {
        var expired = 0;
        foreach (var booking in bookings)
        {
            if (!booking.Expire())
                continue;

            await bookingRepository.UpdateAsync(booking, cancellationToken);
            expired++;
        }
        return expired;
    }
}
