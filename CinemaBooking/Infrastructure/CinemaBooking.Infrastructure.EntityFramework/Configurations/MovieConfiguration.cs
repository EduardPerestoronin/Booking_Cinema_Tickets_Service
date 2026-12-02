using CinemaBooking.Domain;
using CinemaBooking.ValueObjects;
using CinemaBooking.ValueObjects.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaBooking.Infrastructure.EntityFramework.Configurations;

public class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> builder)
    {
        builder.ToTable("movies");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").IsRequired()
            .ValueGeneratedNever();

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .IsRequired()
            .HasConversion(title => title.Value, str => new MovieTitle(str))
            .HasMaxLength(MovieTitleValidator.MAX_LENGTH);

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .IsRequired()
            .HasConversion(desc => desc.Value, str => new MovieDescription(str));

        builder.Property(x => x.Duration)
            .HasColumnName("duration")
            .IsRequired()
            .HasConversion(dur => dur.Value, val => new Duration(val));

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasConversion(
                src => src.Kind == DateTimeKind.Utc ? src : DateTime.SpecifyKind(src, DateTimeKind.Utc),
                dst => dst.Kind == DateTimeKind.Utc ? dst : DateTime.SpecifyKind(dst, DateTimeKind.Utc));

        builder.HasOne(x => x.Creator)
            .WithMany()
            .HasForeignKey("created_by_admin_id")
            .HasPrincipalKey(a => a.Id)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
        builder.Property<Guid>("created_by_admin_id")
            .HasColumnName("created_by_admin_id")
            .IsRequired();
        builder.HasIndex("created_by_admin_id").HasDatabaseName("idx_movies_created_by");
    }
}
