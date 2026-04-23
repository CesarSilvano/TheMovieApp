using System.Text.Json.Serialization;

namespace MovieAppAPI.Integrations.Tmdb.Models;

public class TmdbGenreDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}