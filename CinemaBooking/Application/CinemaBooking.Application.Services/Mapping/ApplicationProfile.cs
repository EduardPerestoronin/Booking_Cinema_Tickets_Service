using AutoMapper;
using CinemaBooking.Application.Models.Administrators;
using CinemaBooking.Application.Models.Bookings;
using CinemaBooking.Application.Models.Halls;
using CinemaBooking.Application.Models.Movies;
using CinemaBooking.Application.Models.Seats;
using CinemaBooking.Application.Models.Sessions;
using CinemaBooking.Application.Models.Users;
using CinemaBooking.Domain;
using CinemaBooking.ValueObjects;

namespace CinemaBooking.Application.Services.Mapping;

public class ApplicationProfile : Profile
{
    public ApplicationProfile()
    {
        CreateMap<Username, string>().ConvertUsing(x => x.Value);
        CreateMap<Email, string>().ConvertUsing(x => x.Value);
        CreateMap<MovieTitle, string>().ConvertUsing(x => x.Value);
        CreateMap<MovieDescription, string>().ConvertUsing(x => x.Value);
        CreateMap<HallName, string>().ConvertUsing(x => x.Value);
        CreateMap<Duration, int>().ConvertUsing(x => x.Value);
        CreateMap<SeatsCapacity, int>().ConvertUsing(x => x.Value);
        CreateMap<RowNumber, int>().ConvertUsing(x => x.Value);
        CreateMap<SeatNumber, int>().ConvertUsing(x => x.Value);

        CreateMap<User, UserModel>();

        CreateMap<Administrator, AdministratorModel>();

        CreateMap<Movie, MovieModel>()
            .ForCtorParam(nameof(MovieModel.AdministratorId), opt => opt.MapFrom(src => src.Creator.Id));

        CreateMap<Seat, SeatModel>();

        CreateMap<Hall, HallModel>()
            .ForMember(dest => dest.Seats, opt => opt.MapFrom(src => src.Seats
                .OrderBy(s => s.Row.Value)
                .ThenBy(s => s.Number.Value)));

        CreateMap<Session, SessionModel>()
            .ForCtorParam(nameof(SessionModel.MovieId), opt => opt.MapFrom(src => src.Movie.Id))
            .ForCtorParam(nameof(SessionModel.MovieTitle), opt => opt.MapFrom(src => src.Movie.Title.Value))
            .ForCtorParam(nameof(SessionModel.HallId), opt => opt.MapFrom(src => src.Hall.Id))
            .ForCtorParam(nameof(SessionModel.HallName), opt => opt.MapFrom(src => src.Hall.Name.Value))
            .ForCtorParam(nameof(SessionModel.Status), opt => opt.MapFrom(src => src.Status.ToString()));

        CreateMap<Booking, BookingModel>()
            .ForCtorParam(nameof(BookingModel.UserId), opt => opt.MapFrom(src => src.User.Id))
            .ForCtorParam(nameof(BookingModel.UserName), opt => opt.MapFrom(src => src.User.Name.Value))
            .ForCtorParam(nameof(BookingModel.SessionId), opt => opt.MapFrom(src => src.Session.Id))
            .ForCtorParam(nameof(BookingModel.MovieTitle), opt => opt.MapFrom(src => src.Session.Movie.Title.Value))
            .ForCtorParam(nameof(BookingModel.HallName), opt => opt.MapFrom(src => src.Session.Hall.Name.Value))
            .ForCtorParam(nameof(BookingModel.SessionStartTime), opt => opt.MapFrom(src => src.Session.StartTime))
            .ForCtorParam(nameof(BookingModel.Status), opt => opt.MapFrom(src => src.Status.ToString()))
            .ForCtorParam(nameof(BookingModel.Seats), opt => opt.MapFrom(src => src.Seats
                .OrderBy(s => s.Row.Value)
                .ThenBy(s => s.Number.Value)))
            .ForMember(dest => dest.Seats, opt => opt.MapFrom(src => src.Seats
                .OrderBy(s => s.Row.Value)
                .ThenBy(s => s.Number.Value)));
    }
}
