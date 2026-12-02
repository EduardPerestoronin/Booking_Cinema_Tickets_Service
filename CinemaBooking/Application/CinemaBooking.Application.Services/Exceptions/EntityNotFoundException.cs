namespace CinemaBooking.Application.Services.Exceptions;

public class EntityNotFoundException(string entityName, Guid id)
    : Exception($"{entityName} with id {id} not found.")
{
    public string EntityName => entityName;
    public Guid Id => id;
}
