using CinemaBooking.Application.Services;
using CinemaBooking.Application.Services.Abstractions;
using CinemaBooking.Application.Services.Mapping;
using CinemaBooking.Domain.Repositories.Abstractions;
using CinemaBooking.Infrastructure.EntityFramework;
using CinemaBooking.Infrastructure.EntityFramework.RepositoriesEF;
using CinemaBooking.WebHost.BackgroundServices;
using CinemaBooking.WebHost.Helpers;
using CinemaBooking.WebHost.Mapping;
using CinemaBooking.WebHost.Middlewares;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString(nameof(ApplicationDbContext));

if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string for ApplicationDbContext is not configured.");
}

builder.Services.AddNpgsql<ApplicationDbContext>(connectionString, options =>
{
    options.MigrationsAssembly("CinemaBooking.Infrastructure.EntityFramework");
});

builder.Services.AddScoped<IUserRepository, EfUserRepository>();
builder.Services.AddScoped<IAdministratorRepository, EfAdministratorRepository>();
builder.Services.AddScoped<IMovieRepository, EfMovieRepository>();
builder.Services.AddScoped<IHallRepository, EfHallRepository>();
builder.Services.AddScoped<ISessionRepository, EfSessionRepository>();
builder.Services.AddScoped<IBookingRepository, EfBookingRepository>();

builder.Services.AddScoped<IUsersApplicationService, UsersApplicationService>();
builder.Services.AddScoped<IAdministratorsApplicationService, AdministratorsApplicationService>();
builder.Services.AddScoped<IHallsApplicationService, HallsApplicationService>();
builder.Services.AddScoped<IMoviesApplicationService, MoviesApplicationService>();
builder.Services.AddScoped<ISessionsApplicationService, SessionsApplicationService>();
builder.Services.AddScoped<IBookingsApplicationService, BookingsApplicationService>();

builder.Services.AddHostedService<BookingExpirationBackgroundService>();

builder.Services.AddAutoMapper(typeof(ApplicationProfile), typeof(PresentationProfile));

builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Cinema Booking API",
        Description = "API микросервиса бронирования билетов в кинотеатр. " +
                      "Авторизации нет: кто действует, передаётся в запросе (userId / administratorId)."
    });
});

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.MigrateDatabase<ApplicationDbContext>()
   .SeedDatabase();

app.Run();
