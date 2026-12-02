using CinemaBooking.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.EntityFramework.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("bookings");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").IsRequired()
            .ValueGeneratedNever();

        builder.Property<Guid>("user_id").HasColumnName("user_id").IsRequired();
        builder.Property<Guid>("session_id").HasColumnName("session_id").IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasConversion(
                src => src.Kind == DateTimeKind.Utc ? src : DateTime.SpecifyKind(src, DateTimeKind.Utc),
                dst => dst.Kind == DateTimeKind.Utc ? dst : DateTime.SpecifyKind(dst, DateTimeKind.Utc));

        builder.Property(x => x.ExpiresAt)
            .HasColumnName("expires_at")
            .IsRequired()
            .HasConversion(
                src => src.Kind == DateTimeKind.Utc ? src : DateTime.SpecifyKind(src, DateTimeKind.Utc),
                dst => dst.Kind == DateTimeKind.Utc ? dst : DateTime.SpecifyKind(dst, DateTimeKind.Utc));

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .IsRequired()
            .HasMaxLength(20)
            .HasConversion<string>();

        builder.HasMany<Seat>("_seats")
            .WithMany()
            .UsingEntity(
                "booking_seats",
                right => right
                    .HasOne(typeof(Seat))
                    .WithMany()
                    .HasForeignKey("seat_id")
                    .HasPrincipalKey(nameof(Seat.Id))
                    .OnDelete(DeleteBehavior.Restrict),
                left => left
                    .HasOne(typeof(Booking))
                    .WithMany()
                    .HasForeignKey("booking_id")
                    .HasPrincipalKey(nameof(Booking.Id))
                    .OnDelete(DeleteBehavior.Cascade),
                j =>
                {
                    j.ToTable("booking_seats");

                    j.Property<Guid>("id")
                        .HasColumnName("id")
                        .ValueGeneratedOnAdd();
                    j.HasKey("id");

                    j.Property<Guid>("booking_id").HasColumnName("booking_id");
                    j.Property<Guid>("seat_id").HasColumnName("seat_id");

                    j.HasIndex("booking_id", "seat_id")
                        .IsUnique()
                        .HasDatabaseName("uk_booking_seat");
                });

        builder.Ignore(x => x.Seats);

        builder.HasIndex("user_id").HasDatabaseName("idx_bookings_user");
        builder.HasIndex("session_id").HasDatabaseName("idx_bookings_session");
        builder.HasIndex(x => x.Status).HasDatabaseName("idx_bookings_status");
    }
}
