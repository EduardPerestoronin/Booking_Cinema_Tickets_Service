using CinemaBooking.Domain;
using CinemaBooking.ValueObjects;
using CinemaBooking.ValueObjects.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.EntityFramework.Configurations;

public class HallConfiguration : IEntityTypeConfiguration<Hall>
{
    public void Configure(EntityTypeBuilder<Hall> builder)
    {
        builder.ToTable("halls");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").IsRequired()
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .IsRequired()
            .HasConversion(name => name.Value, str => new HallName(str))
            .HasMaxLength(HallNameValidator.MAX_LENGTH);

        builder.Property(x => x.TotalSeats)
            .HasColumnName("total_seats")
            .IsRequired()
            .HasConversion(cap => cap.Value, val => new SeatsCapacity(val));

        builder.HasMany<Seat>("_seats")
            .WithOne(s => s.Hall)
            .HasForeignKey("hall_id")
            .HasPrincipalKey(h => h.Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(x => x.Seats);
    }
}
