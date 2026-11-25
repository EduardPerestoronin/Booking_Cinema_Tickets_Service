using CinemaBooking.Domain;
using CinemaBooking.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.EntityFramework.Configurations;

public class SeatConfiguration : IEntityTypeConfiguration<Seat>
{
    public void Configure(EntityTypeBuilder<Seat> builder)
    {
        builder.ToTable("seats");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").IsRequired()
            .ValueGeneratedNever();

        builder.Property(x => x.Row)
            .HasColumnName("row_number")
            .IsRequired()
            .HasConversion(row => row.Value, val => new RowNumber(val));

        builder.Property(x => x.Number)
            .HasColumnName("seat_number")
            .IsRequired()
            .HasConversion(num => num.Value, val => new SeatNumber(val));

        builder.HasIndex("hall_id", nameof(Seat.Row), nameof(Seat.Number))
            .IsUnique()
            .HasDatabaseName("uk_seat_position");
    }
}
