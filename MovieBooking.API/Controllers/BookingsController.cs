using Microsoft.AspNetCore.Mvc;
using MovieBooking.Application.DTOs;
using MovieBooking.Application.Interfaces;

namespace MovieBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController(IBookingService bookingService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto bookingDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (success, bookingId, message) = await bookingService.CreateBookingAsync(bookingDto);

        if (success)
        {
            // Trả về 201 Created với route để get booking detail (nếu có)
            return CreatedAtAction(nameof(GetBooking), new { id = bookingId }, new { BookingId = bookingId, Message = message });
        }
        else
        {
            return BadRequest(new { Message = message });
        }
    }

    // GET api/bookings/{id} - Placeholder for getting a specific booking
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBooking(string id)
    {
    // Implement later
    var details = await Task.FromResult($"Details for booking {id}");
    return Ok(details);
    }
}