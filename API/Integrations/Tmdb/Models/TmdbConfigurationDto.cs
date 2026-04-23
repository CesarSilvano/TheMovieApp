using System.Text.Json.Serialization;

namespace MovieAppAPI.Integrations.Tmdb.Models;

public class TmdbConfigurationDto
{
    [JsonPropertyName("images")]
    public TmdbImagesConfigurationDto Images { get; set; } = new();
}