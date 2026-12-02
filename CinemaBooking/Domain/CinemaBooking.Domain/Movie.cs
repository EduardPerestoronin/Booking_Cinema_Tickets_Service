using CinemaBooking.Domain.Base;
using CinemaBooking.Domain.Exceptions;
using CinemaBooking.ValueObjects;

namespace CinemaBooking.Domain;

public class Movie : Entity<Guid>
{
    public MovieTitle Title { get; private set; } = default!;
    public MovieDescription Description { get; private set; } = default!;
    public Duration Duration { get; private set; } = default!;
    public DateTime CreatedAt { get; }
    public Administrator Creator { get; } = default!;

    protected Movie() { }

    public Movie(MovieTitle title, MovieDescription description, Duration duration, DateTime createdAt, Administrator creator)
        : this(Guid.NewGuid(), title, description, duration, createdAt, creator) { }

    protected Movie(Guid id, MovieTitle title, MovieDescription description, Duration duration, DateTime createdAt, Administrator creator)
        : base(id)
    {
        Title = title ?? throw new ArgumentNullValueException(nameof(title));
        Description = description ?? throw new ArgumentNullValueException(nameof(description));
        Duration = duration ?? throw new ArgumentNullValueException(nameof(duration));
        Creator = creator ?? throw new ArgumentNullValueException(nameof(creator));
        CreatedAt = createdAt;
    }
}
