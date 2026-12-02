using System;
using CinemaBooking.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CinemaBooking.Infrastructure.EntityFramework.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20260526071715_Initial")]
    partial class Initial
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.8")
                .HasAnnotation("Relational:MaxIdentifierLength", 63);

            NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

            modelBuilder.Entity("CinemaBooking.Domain.Administrator", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("created_at");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("character varying(100)")
                        .HasColumnName("email");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("character varying(50)")
                        .HasColumnName("name");

                    b.HasKey("Id");

                    b.HasIndex("Email")
                        .IsUnique()
                        .HasDatabaseName("uk_administrators_email");

                    b.ToTable("administrators", (string)null);
                });

            modelBuilder.Entity("CinemaBooking.Domain.Booking", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("created_at");

                    b.Property<DateTime>("ExpiresAt")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("expires_at");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)")
                        .HasColumnName("status");

                    b.Property<Guid>("session_id")
                        .HasColumnType("uuid")
                        .HasColumnName("session_id");

                    b.Property<Guid>("user_id")
                        .HasColumnType("uuid")
                        .HasColumnName("user_id");

                    b.HasKey("Id");

                    b.HasIndex("Status")
                        .HasDatabaseName("idx_bookings_status");

                    b.HasIndex("session_id")
                        .HasDatabaseName("idx_bookings_session");

                    b.HasIndex("user_id")
                        .HasDatabaseName("idx_bookings_user");

                    b.ToTable("bookings", (string)null);
                });

            modelBuilder.Entity("CinemaBooking.Domain.Hall", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("character varying(50)")
                        .HasColumnName("name");

                    b.Property<int>("TotalSeats")
                        .HasColumnType("integer")
                        .HasColumnName("total_seats");

                    b.HasKey("Id");

                    b.ToTable("halls", (string)null);
                });

            modelBuilder.Entity("CinemaBooking.Domain.Movie", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("created_at");

                    b.Property<string>("Description")
                        .IsRequired()
                        .HasColumnType("text")
                        .HasColumnName("description");

                    b.Property<int>("Duration")
                        .HasColumnType("integer")
                        .HasColumnName("duration");

                    b.Property<string>("Title")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("character varying(200)")
                        .HasColumnName("title");

                    b.Property<Guid>("created_by_admin_id")
                        .HasColumnType("uuid")
                        .HasColumnName("created_by_admin_id");

                    b.HasKey("Id");

                    b.HasIndex("created_by_admin_id")
                        .HasDatabaseName("idx_movies_created_by");

                    b.ToTable("movies", (string)null);
                });

            modelBuilder.Entity("CinemaBooking.Domain.Seat", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<int>("Number")
                        .HasColumnType("integer")
                        .HasColumnName("seat_number");

                    b.Property<int>("Row")
                        .HasColumnType("integer")
                        .HasColumnName("row_number");

                    b.Property<Guid>("hall_id")
                        .HasColumnType("uuid");

                    b.HasKey("Id");

                    b.HasIndex("hall_id", "Row", "Number")
                        .IsUnique()
                        .HasDatabaseName("uk_seat_position");

                    b.ToTable("seats", (string)null);
                });

            modelBuilder.Entity("CinemaBooking.Domain.Session", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<DateTime>("StartTime")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("start_time");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)")
                        .HasColumnName("status");

                    b.Property<Guid>("created_by_admin_id")
                        .HasColumnType("uuid")
                        .HasColumnName("created_by_admin_id");

                    b.Property<Guid>("hall_id")
                        .HasColumnType("uuid")
                        .HasColumnName("hall_id");

                    b.Property<Guid>("movie_id")
                        .HasColumnType("uuid")
                        .HasColumnName("movie_id");

                    b.HasKey("Id");

                    b.HasIndex("StartTime")
                        .HasDatabaseName("idx_sessions_start_time");

                    b.HasIndex("created_by_admin_id")
                        .HasDatabaseName("idx_sessions_created_by");

                    b.HasIndex("hall_id")
                        .HasDatabaseName("idx_sessions_hall");

                    b.HasIndex("movie_id")
                        .HasDatabaseName("idx_sessions_movie");

                    b.ToTable("sessions", (string)null);
                });

            modelBuilder.Entity("CinemaBooking.Domain.User", b =>
                {
                    b.Property<Guid>("Id")
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("created_at");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("character varying(100)")
                        .HasColumnName("email");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("character varying(50)")
                        .HasColumnName("name");

                    b.HasKey("Id");

                    b.HasIndex("Email")
                        .IsUnique()
                        .HasDatabaseName("uk_users_email");

                    b.ToTable("users", (string)null);
                });

            modelBuilder.Entity("booking_seats", b =>
                {
                    b.Property<Guid>("id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("uuid")
                        .HasColumnName("id");

                    b.Property<Guid>("booking_id")
                        .HasColumnType("uuid")
                        .HasColumnName("booking_id");

                    b.Property<Guid>("seat_id")
                        .HasColumnType("uuid")
                        .HasColumnName("seat_id");

                    b.HasKey("id");

                    b.HasIndex("seat_id");

                    b.HasIndex("booking_id", "seat_id")
                        .IsUnique()
                        .HasDatabaseName("uk_booking_seat");

                    b.ToTable("booking_seats", (string)null);
                });

            modelBuilder.Entity("CinemaBooking.Domain.Booking", b =>
                {
                    b.HasOne("CinemaBooking.Domain.Session", "Session")
                        .WithMany("_bookings")
                        .HasForeignKey("session_id")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("CinemaBooking.Domain.User", "User")
                        .WithMany("_bookings")
                        .HasForeignKey("user_id")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Session");

                    b.Navigation("User");
                });

            modelBuilder.Entity("CinemaBooking.Domain.Movie", b =>
                {
                    b.HasOne("CinemaBooking.Domain.Administrator", "Creator")
                        .WithMany()
                        .HasForeignKey("created_by_admin_id")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Creator");
                });

            modelBuilder.Entity("CinemaBooking.Domain.Seat", b =>
                {
                    b.HasOne("CinemaBooking.Domain.Hall", "Hall")
                        .WithMany("_seats")
                        .HasForeignKey("hall_id")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Hall");
                });

            modelBuilder.Entity("CinemaBooking.Domain.Session", b =>
                {
                    b.HasOne("CinemaBooking.Domain.Administrator", "Creator")
                        .WithMany()
                        .HasForeignKey("created_by_admin_id")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("CinemaBooking.Domain.Hall", "Hall")
                        .WithMany()
                        .HasForeignKey("hall_id")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("CinemaBooking.Domain.Movie", "Movie")
                        .WithMany()
                        .HasForeignKey("movie_id")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Creator");

                    b.Navigation("Hall");

                    b.Navigation("Movie");
                });

            modelBuilder.Entity("booking_seats", b =>
                {
                    b.HasOne("CinemaBooking.Domain.Booking", null)
                        .WithMany()
                        .HasForeignKey("booking_id")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("CinemaBooking.Domain.Seat", null)
                        .WithMany()
                        .HasForeignKey("seat_id")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();
                });

            modelBuilder.Entity("CinemaBooking.Domain.Hall", b =>
                {
                    b.Navigation("_seats");
                });

            modelBuilder.Entity("CinemaBooking.Domain.Session", b =>
                {
                    b.Navigation("_bookings");
                });

            modelBuilder.Entity("CinemaBooking.Domain.User", b =>
                {
                    b.Navigation("_bookings");
                });
#pragma warning restore 612, 618
        }
    }
}
