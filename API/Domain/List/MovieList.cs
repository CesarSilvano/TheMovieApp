namespace MovieAppAPI.Domain.List;

public class MovieList
{
    public int Id { get; set; }
    public int OwnerUserId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public bool IsPublic { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<MovieListMovie> Movies { get; set; }

    public MovieList()
    {
        Name = string.Empty;
        Description = string.Empty;
        CreatedAt = DateTime.Now;
        Movies = [];
    }

    public override string ToString() =>
        Name;
}