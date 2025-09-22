namespace MovieBooking.Application.DTOs;

public class MovieDto
{
    public required string MovieId { get; set; }
    public required string Title { get; set; }
    public int RuntimeMinutes { get; set; }
    public string? Plot { get; set; }
    public string? PosterUrl { get; set; }
}