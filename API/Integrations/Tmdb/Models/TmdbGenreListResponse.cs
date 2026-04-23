using System.Text.Json.Serialization;

namespace MovieAppAPI.Integrations.Tmdb.Models;

public class TmdbGenreListResponse
{
    [JsonPropertyName("genres")]
    public List<TmdbGenreDto> Genres { get; set; } = [];
}