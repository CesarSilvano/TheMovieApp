namespace MovieAppAPI.Domain.Movies;

public class PagedResult<T>
{
    public int Page { get; set; }
    public int TotalPages { get; set; }
    public int TotalResults { get; set; }
    public List<T> Items { get; set; } = [];
}