using CinemaBooking.Domain;
using CinemaBooking.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Infrastructure.EntityFramework.Seeding;

public static class ApplicationDbContextSeed
{
    public static readonly Guid AdministratorId = Guid.Parse("a0000000-0000-0000-0000-000000000001");
    public static readonly Guid FirstUserId = Guid.Parse("c0000000-0000-0000-0000-000000000001");
    public static readonly Guid SecondUserId = Guid.Parse("c0000000-0000-0000-0000-000000000002");
    public static readonly Guid SmallHallId = Guid.Parse("b0000000-0000-0000-0000-000000000001");
    public static readonly Guid BigHallId = Guid.Parse("b0000000-0000-0000-0000-000000000002");

    public static async Task SeedAsync(ApplicationDbContext context, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        if (await context.Administrators.FindAsync(new object[] { AdministratorId }, cancellationToken) is null)
            context.Administrators.Add(new Administrator(AdministratorId, new Username("Администратор"), new Email("admin@cinema.ru"), now));

        if (await context.Users.FindAsync(new object[] { FirstUserId }, cancellationToken) is null)
            context.Users.Add(new User(FirstUserId, new Username("Алексей"), new Email("alexey@mail.ru"), now));

        if (await context.Users.FindAsync(new object[] { SecondUserId }, cancellationToken) is null)
            context.Users.Add(new User(SecondUserId, new Username("Мария"), new Email("maria@mail.ru"), now));

        if (await context.Halls.FindAsync(new object[] { SmallHallId }, cancellationToken) is null)
            context.Halls.Add(new Hall(SmallHallId, new HallName("Зал 1"), new SeatsCapacity(30), seatsPerRow: 10));

        if (await context.Halls.FindAsync(new object[] { BigHallId }, cancellationToken) is null)
            context.Halls.Add(new Hall(BigHallId, new HallName("Зал 2 VIP"), new SeatsCapacity(20), seatsPerRow: 5));

        if (context.ChangeTracker.HasChanges())
            await context.SaveChangesAsync(cancellationToken);
    }
}
