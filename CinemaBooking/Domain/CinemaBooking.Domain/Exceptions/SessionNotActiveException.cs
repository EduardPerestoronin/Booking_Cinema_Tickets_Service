namespace CinemaBooking.Domain.Exceptions;

public class SessionNotActiveException(Session session)
    : InvalidOperationException($"Session {session.Id} is not active (current status: {session.Status}).")
{
    public Session Session => session;
}
