using AutoMapper;
using CinemaBooking.Application.Models.Administrators;
using CinemaBooking.Application.Models.Bookings;
using CinemaBooking.Application.Models.Halls;
using CinemaBooking.Application.Models.Movies;
using CinemaBooking.Application.Models.Seats;
using CinemaBooking.Application.Models.Sessions;
using CinemaBooking.Application.Models.Users;
using CinemaBooking.WebHost.Requests.Bookings;
using CinemaBooking.WebHost.Requests.Movies;
using CinemaBooking.WebHost.Requests.Sessions;
using CinemaBooking.WebHost.Responses.Administrators;
using CinemaBooking.WebHost.Responses.Bookings;
using CinemaBooking.WebHost.Responses.Halls;
using CinemaBooking.WebHost.Responses.Movies;
using CinemaBooking.WebHost.Responses.Seats;
using CinemaBooking.WebHost.Responses.Sessions;
using CinemaBooking.WebHost.Responses.Users;

namespace CinemaBooking.WebHost.Mapping;

public class PresentationProfile : Profile
{
    public PresentationProfile()
    {
        CreateMap<UserModel, UserShortResponse>();
        CreateMap<UserModel, UserDetailedResponse>();

        CreateMap<AdministratorModel, AdministratorShortResponse>();
        CreateMap<AdministratorModel, AdministratorDetailedResponse>();

        CreateMap<MovieModel, MovieShortResponse>();
        CreateMap<MovieModel, MovieDetailedResponse>();
        CreateMap<CreateMovieRequest, CreateMovieModel>();

        CreateMap<SeatModel, SeatResponse>();
        CreateMap<SessionSeatModel, SessionSeatResponse>();

        CreateMap<HallModel, HallShortResponse>();
        CreateMap<HallModel, HallDetailedResponse>();

        CreateMap<SessionModel, SessionShortResponse>();
        CreateMap<SessionModel, SessionDetailedResponse>();
        CreateMap<CreateSessionRequest, CreateSessionModel>();

        CreateMap<BookingModel, BookingShortResponse>();
        CreateMap<BookingModel, BookingDetailedResponse>();
        CreateMap<StartBookingRequest, StartBookingModel>();
    }
}
