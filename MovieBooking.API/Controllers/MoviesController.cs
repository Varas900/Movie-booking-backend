using Microsoft.AspNetCore.Mvc;
using MovieBooking.Application.DTOs;
using MovieBooking.Core.Interfaces;

namespace MovieBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController(IMovieRepository movieRepository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies()
    {
        var movies = await movieRepository.GetAllAsync();
        var movieDtos = movies.Select(m => new MovieDto
        {
            MovieId = m.MovieId,
            Title = m.Title,
            RuntimeMinutes = m.RuntimeMinutes,
            Plot = m.Plot,
            PosterUrl = m.PosterUrl
        }).ToList();

        return Ok(movieDtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(string id)
    {
        var movie = await movieRepository.GetByIdAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        var movieDto = new MovieDto
        {
            MovieId = movie.MovieId,
            Title = movie.Title,
            RuntimeMinutes = movie.RuntimeMinutes,
            Plot = movie.Plot,
            PosterUrl = movie.PosterUrl
        };

        return Ok(movieDto);
    }
}