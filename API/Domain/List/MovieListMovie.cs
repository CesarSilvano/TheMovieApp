namespace MovieAppAPI.Domain.List;

public class MovieListMovie
{
    public int MovieId { get; set; }
    public string Title { get; set; }
    public string OriginalTitle { get; set; }
    public string PosterUrl { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public decimal VoteAverage { get; set; }

    public MovieListMovie()
    {
        Title = string.Empty;
        OriginalTitle = string.Empty;
        PosterUrl = string.Empty;
    }

    public override string ToString() => 
        Title;
}