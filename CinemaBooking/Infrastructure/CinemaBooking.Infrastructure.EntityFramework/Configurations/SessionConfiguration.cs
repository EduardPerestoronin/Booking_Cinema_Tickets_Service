using CinemaBooking.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.EntityFramework.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("sessions");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").IsRequired()
            .ValueGeneratedNever();

        builder.HasOne(x => x.Movie)
            .WithMany()
            .HasForeignKey("movie_id")
            .HasPrincipalKey(m => m.Id)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
        builder.Property<Guid>("movie_id").HasColumnName("movie_id").IsRequired();

        builder.HasOne(x => x.Hall)
            .WithMany()
            .HasForeignKey("hall_id")
            .HasPrincipalKey(h => h.Id)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
        builder.Property<Guid>("hall_id").HasColumnName("hall_id").IsRequired();

        builder.Property(x => x.StartTime)
            .HasColumnName("start_time")
            .IsRequired()
            .HasConversion(
                src => src.Kind == DateTimeKind.Utc ? src : DateTime.SpecifyKind(src, DateTimeKind.Utc),
                dst => dst.Kind == DateTimeKind.Utc ? dst : DateTime.SpecifyKind(dst, DateTimeKind.Utc));

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .IsRequired()
            .HasMaxLength(20)
            .HasConversion<string>();

        builder.Ignore(x => x.EndTime);

        builder.HasMany<Booking>("_bookings")
            .WithOne(b => b.Session)
            .HasForeignKey("session_id")
            .HasPrincipalKey(s => s.Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(x => x.Bookings);

        builder.HasOne(x => x.Creator)
            .WithMany()
            .HasForeignKey("created_by_admin_id")
            .HasPrincipalKey(a => a.Id)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
        builder.Property<Guid>("created_by_admin_id")
            .HasColumnName("created_by_admin_id")
            .IsRequired();

        builder.HasIndex("movie_id").HasDatabaseName("idx_sessions_movie");
        builder.HasIndex("hall_id").HasDatabaseName("idx_sessions_hall");
        builder.HasIndex(x => x.StartTime).HasDatabaseName("idx_sessions_start_time");
        builder.HasIndex("created_by_admin_id").HasDatabaseName("idx_sessions_created_by");
    }
}
