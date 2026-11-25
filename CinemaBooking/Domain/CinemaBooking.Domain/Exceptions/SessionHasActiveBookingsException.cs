namespace CinemaBooking.Domain.Exceptions;

public class SessionHasActiveBookingsException(Session session)
    : InvalidOperationException($"Session {session.Id} cannot be changed or deleted: it has active bookings.")
{
    public Session Session => session;
}
