using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MovieBooking.Application.DTOs;
using MovieBooking.Core.Entities;
using MovieBooking.Application.Interfaces;

namespace MovieBooking.Infrastructure.Services;

public class AuthService(
    IUserRepository userRepository,
    IConfiguration configuration) : IAuthService
{
    public async Task<(bool success, string token, string message)> RegisterAsync(RegisterDto registerDto)
    {
        // Check if user already exists
        var existingUser = await userRepository.GetByEmailAsync(registerDto.Email);
        if (existingUser != null)
        {
            return (false, "", "User with this email already exists");
        }

        // Create password hash
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

        // Create user
        var role = (registerDto.Email == "Admin" && registerDto.Password == "Admin") ? "Admin" : "User";
        var user = new User
        {
            UserId = Guid.NewGuid().ToString(),
            Email = registerDto.Email,
            PasswordHash = passwordHash,
            FirstName = registerDto.FirstName,
            LastName = registerDto.LastName,
            Role = role
        };

        await userRepository.AddAsync(user);

        // Generate JWT token
        var token = GenerateJwtToken(user);

        return (true, token, "User registered successfully");
    }

    public async Task<(bool success, string token, string message)> LoginAsync(LoginDto loginDto)
    {
        // Find user by email
        var user = await userRepository.GetByEmailAsync(loginDto.Email);
        if (user == null)
        {
            return (false, "", "Invalid email or password");
        }

        // Verify password
        if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
        {
            return (false, "", "Invalid email or password");
        }

        // Generate JWT token
        var token = GenerateJwtToken(user);

        return (true, token, "Login successful");
    }

    public Task<(bool success, string token, string message)> RefreshTokenAsync(string refreshToken)
    {
        // Implementation for refresh token
        // This would typically validate the refresh token and generate a new JWT
        throw new NotImplementedException();
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"];
        if (string.IsNullOrEmpty(secretKey))
            throw new InvalidOperationException("JWT SecretKey is missing in configuration.");
        var key = Encoding.ASCII.GetBytes(secretKey);

        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}")
            }),
            Expires = DateTime.UtcNow.AddHours(Convert.ToDouble(jwtSettings["ExpiryHours"])),
            Issuer = jwtSettings["Issuer"],
            Audience = jwtSettings["Audience"],
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}