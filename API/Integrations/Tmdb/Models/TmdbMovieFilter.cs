namespace MovieAppAPI.Integrations.Tmdb.Models;

public class TmdbMovieFilter
{
    public int Page { get; set; } = 1;
    public string Language { get; set; } = "pt-BR";
    public string Region { get; set; } = "BR";
    public bool IncludeAdult { get; set; } = false;
    public bool IncludeVideo { get; set; } = false;
    public string? SortBy { get; set; } = "popularity.desc";
    public int? PrimaryReleaseYear { get; set; }
    public string? ReleaseDateGte { get; set; }
    public string? ReleaseDateLte { get; set; }
    public string? WithGenres { get; set; }
}