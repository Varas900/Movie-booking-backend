using Microsoft.AspNetCore.Mvc;
using MovieBooking.API.Attributes;
using MovieBooking.Application.DTOs;
using MovieBooking.Application.Interfaces;
namespace MovieBooking.API.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/[controller]")]
    [AuthorizeRoles("Admin")]
    public class MoviesManagementController : ControllerBase
    {
        private readonly IMovieManagementService movieManagementService;
        public MoviesManagementController(IMovieManagementService movieManagementService)
        {
            this.movieManagementService = movieManagementService;
        }
        [HttpPost]
        public async Task<IActionResult> CreateMovie([FromBody] CreateMovieDto movieDto)
        {
            var result = await movieManagementService.CreateMovieAsync(movieDto);
            var success = result.success;
            var message = result.message;
            if (success)
            {
                return Ok(new { Message = message });
            }
            return BadRequest(new { Message = message });
        }
        [HttpPut("{movieId}")]
        public async Task<IActionResult> UpdateMovie(string movieId, [FromBody] CreateMovieDto movieDto)
        {
            var result = await movieManagementService.UpdateMovieAsync(movieId, movieDto);
            var success = result.success;
            var message = result.message;
            if (success)
            {
                return Ok(new { Message = message });
            }
            return BadRequest(new { Message = message });
        }
        [HttpDelete("{movieId}")]
        public async Task<IActionResult> DeleteMovie(string movieId)
        {
            var result = await movieManagementService.DeleteMovieAsync(movieId);
            var success = result.success;
            var message = result.message;
            if (success)
            {
                return Ok(new { Message = message });
            }
            return BadRequest(new { Message = message });
        }

        // ...existing code...
    }
}