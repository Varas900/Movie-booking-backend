namespace MovieBooking.Core.Entities;

public class Movie
{
    public required string MovieId { get; set; } // IMDB ID hoặc tự生成
    public required string Title { get; set; }
    public int RuntimeMinutes { get; set; }
    public string? Plot { get; set; }
    public string? PosterUrl { get; set; }

    // Navigation property
    public List<Showtime> Showtimes { get; set; } = new();
}