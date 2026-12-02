namespace CinemaBooking.Domain.Exceptions;

public class SessionTimeConflictException(Session conflictingSession, DateTime requestedStart, DateTime requestedEnd)
    : InvalidOperationException(
        $"Hall {conflictingSession.Hall.Name} is busy from {requestedStart:u} to {requestedEnd:u}: " +
        $"it overlaps with session {conflictingSession.Id} ({conflictingSession.StartTime:u} - {conflictingSession.EndTime:u}).")
{
    public Session ConflictingSession => conflictingSession;
    public DateTime RequestedStart => requestedStart;
    public DateTime RequestedEnd => requestedEnd;
}
