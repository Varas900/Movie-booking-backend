using Microsoft.Extensions.DependencyInjection;
using MovieBooking.Core.Interfaces;
using MovieBooking.Application.Interfaces;
using MovieBooking.Application.Services;
using MovieBooking.Infrastructure.Data;
using MovieBooking.Infrastructure.Data.Repositories;
using MovieBooking.Infrastructure.Services;

namespace MovieBooking.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Repositories
        services.AddScoped<IMovieRepository, MovieRepository>();
        services.AddScoped<IShowtimeRepository, ShowtimeRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
    services.AddScoped<MovieBooking.Application.Interfaces.IUserRepository, UserRepository>();
        
        // Services
    services.AddScoped<MovieBooking.Application.Interfaces.IAuthService, MovieBooking.Infrastructure.Services.AuthService>();
    services.AddScoped<IMovieManagementService, MovieManagementService>();
        
        return services;
    }
}