using CinemaBooking.Infrastructure.EntityFramework;
using CinemaBooking.Infrastructure.EntityFramework.Seeding;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.WebHost.Helpers;

public static class MigrationManager
{
    public static IHost MigrateDatabase<T>(this IHost host) where T : DbContext
    {
        using var scope = host.Services.CreateScope();
        var appContext = scope.ServiceProvider.GetRequiredService<T>();
        appContext.Database.Migrate();
        return host;
    }

    public static IHost SeedDatabase(this IHost host)
    {
        using var scope = host.Services.CreateScope();
        var appContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        ApplicationDbContextSeed.SeedAsync(appContext).GetAwaiter().GetResult();
        return host;
    }
}
