namespace MovieAppAPI.Domain.Movies;

public class MovieDetails
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string OriginalTitle { get; set; } = string.Empty;
    public string Overview { get; set; } = string.Empty;
    public DateTime? ReleaseDate { get; set; }
    public decimal VoteAverage { get; set; }
    public int VoteCount { get; set; }
    public int? Runtime { get; set; }
    public string? PosterUrl { get; set; }
    public string? BackdropUrl { get; set; }
    public List<MovieGenre> Genres { get; set; } = [];
}