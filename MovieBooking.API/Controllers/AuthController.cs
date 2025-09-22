using Microsoft.AspNetCore.Mvc;
using MovieBooking.Application.DTOs;
using MovieBooking.Application.Interfaces;

namespace MovieBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
    var result = await authService.RegisterAsync(registerDto);
    var success = result.success;
    var token = result.token;
    var message = result.message;

        if (success)
        {
            return Ok(new { Token = token, Message = message });
        }

        return BadRequest(new { Message = message });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
    var result = await authService.LoginAsync(loginDto);
    var success = result.success;
    var token = result.token;
    var message = result.message;

        if (success)
        {
            return Ok(new { Token = token, Message = message });
        }

        return Unauthorized(new { Message = message });
    }
}