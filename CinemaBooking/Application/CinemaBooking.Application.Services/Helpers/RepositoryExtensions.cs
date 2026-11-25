using CinemaBooking.Application.Services.Exceptions;
using CinemaBooking.Domain.Base;
using CinemaBooking.Domain.Repositories.Abstractions.Base;

namespace CinemaBooking.Application.Services.Helpers;

internal static class RepositoryExtensions
{
    public static async Task<TEntity> GetRequiredAsync<TEntity>(
        this IRepository<TEntity, Guid> repository, Guid id, CancellationToken cancellationToken)
        where TEntity : Entity<Guid>
        => await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException(typeof(TEntity).Name, id);
}
