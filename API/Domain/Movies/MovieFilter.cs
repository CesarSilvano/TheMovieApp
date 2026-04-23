namespace MovieAppAPI.Domain.Movies;

public class MovieFilter
{
    public int Page { get; set; } = 1;
    public string Language { get; set; } = "pt-BR";
    public string Region { get; set; } = "BR";
    public bool IncludeAdult { get; set; } = false;
    public bool IncludeVideo { get; set; } = false;
    public string SortBy { get; set; } = "popularity.desc";
    public int? PrimaryReleaseYear { get; set; }
    public DateTime? ReleaseDateGte { get; set; }
    public DateTime? ReleaseDateLte { get; set; }
    public List<int> GenreIds { get; set; } = [];
}