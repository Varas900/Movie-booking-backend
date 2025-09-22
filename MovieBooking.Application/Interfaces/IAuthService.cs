using MovieBooking.Application.DTOs;

namespace MovieBooking.Application.Interfaces;

public interface IAuthService
{
    Task<(bool success, string token, string message)> RegisterAsync(RegisterDto registerDto);
    Task<(bool success, string token, string message)> LoginAsync(LoginDto loginDto);
}
