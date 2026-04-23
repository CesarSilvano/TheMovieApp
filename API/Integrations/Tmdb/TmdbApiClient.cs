using MovieAppAPI.Integrations.Tmdb.Models;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace MovieAppAPI.Integrations.Tmdb;

public sealed class TmdbApiClient : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public TmdbApiClient(string bearerToken)
    {
        if (string.IsNullOrWhiteSpace(bearerToken))
            throw new ArgumentException("O bearer token do TMDB não pode ser vazio.", nameof(bearerToken));

        _httpClient = new HttpClient { BaseAddress = new Uri("https://api.themoviedb.org/3/") };
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    public Task<TmdbPagedResponse<TmdbMovieSummaryDto>> GetPopularMoviesAsync(int page = 1, string language = "pt-BR", string region = "BR", CancellationToken cancellationToken = default)
    {
        string url = $"movie/popular?page={page}&language={Uri.EscapeDataString(language)}&region={Uri.EscapeDataString(region)}";
        return GetAsync<TmdbPagedResponse<TmdbMovieSummaryDto>>(url, cancellationToken);
    }

    public Task<TmdbPagedResponse<TmdbMovieSummaryDto>> GetTrendingMoviesAsync(string timeWindow = "week", string language = "pt-BR", CancellationToken cancellationToken = default)
    {
        if (timeWindow != "day" && timeWindow != "week")
            throw new ArgumentException("timeWindow deve ser 'day' ou 'week'.");

        string url = $"trending/movie/{timeWindow}?language={Uri.EscapeDataString(language)}";
        return GetAsync<TmdbPagedResponse<TmdbMovieSummaryDto>>(url, cancellationToken);
    }

    public Task<TmdbMovieDetailsDto> GetMovieDetailsAsync(int movieId, string language = "pt-BR", CancellationToken cancellationToken = default)
    {
        string url = $"movie/{movieId}?language={Uri.EscapeDataString(language)}";
        return GetAsync<TmdbMovieDetailsDto>(url, cancellationToken);
    }

    public Task<TmdbPagedResponse<TmdbMovieSummaryDto>> SearchMoviesAsync(string query, int page = 1, string language = "pt-BR", bool includeAdult = false, string region = "BR", CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentException("O texto da busca não pode ser vazio.", nameof(query));

        string url =
            $"search/movie?query={Uri.EscapeDataString(query)}" +
            $"&page={page}" +
            $"&language={Uri.EscapeDataString(language)}" +
            $"&include_adult={includeAdult.ToString().ToLower()}" +
            $"&region={Uri.EscapeDataString(region)}";

        return GetAsync<TmdbPagedResponse<TmdbMovieSummaryDto>>(url, cancellationToken);
    }

    public Task<TmdbPagedResponse<TmdbMovieSummaryDto>> DiscoverMoviesAsync(TmdbMovieFilter filter, CancellationToken cancellationToken = default)
    {
        filter ??= new TmdbMovieFilter();

        var queryParams = new List<string>
        {
            $"page={filter.Page}",
            $"language={Uri.EscapeDataString(filter.Language)}",
            $"include_adult={filter.IncludeAdult.ToString().ToLower()}",
            $"include_video={filter.IncludeVideo.ToString().ToLower()}"
        };

        if (!string.IsNullOrWhiteSpace(filter.Region))
            queryParams.Add($"region={Uri.EscapeDataString(filter.Region)}");

        if (!string.IsNullOrWhiteSpace(filter.SortBy))
            queryParams.Add($"sort_by={Uri.EscapeDataString(filter.SortBy)}");

        if (filter.PrimaryReleaseYear.HasValue)
            queryParams.Add($"primary_release_year={filter.PrimaryReleaseYear.Value}");

        if (!string.IsNullOrWhiteSpace(filter.ReleaseDateGte))
            queryParams.Add($"release_date.gte={Uri.EscapeDataString(filter.ReleaseDateGte)}");

        if (!string.IsNullOrWhiteSpace(filter.ReleaseDateLte))
            queryParams.Add($"release_date.lte={Uri.EscapeDataString(filter.ReleaseDateLte)}");

        if (!string.IsNullOrWhiteSpace(filter.WithGenres))
            queryParams.Add($"with_genres={Uri.EscapeDataString(filter.WithGenres)}");

        string url = $"discover/movie?{string.Join("&", queryParams)}";
        return GetAsync<TmdbPagedResponse<TmdbMovieSummaryDto>>(url, cancellationToken);
    }

    private async Task<T> GetAsync<T>(string relativeUrl, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await _httpClient.GetAsync(relativeUrl, cancellationToken);
        string json = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Erro ao consumir TMDB. Status: {(int)response.StatusCode} - {response.ReasonPhrase}. Resposta: {json}");

        T? result = JsonSerializer.Deserialize<T>(json, _jsonOptions);
        return result == null ? throw new InvalidOperationException("Não foi possível desserializar a resposta do TMDB.") : result;
    }

    public void Dispose() =>
        _httpClient.Dispose();

    public Task<TmdbGenreListResponse> GetMovieGenresAsync(string language = "pt-BR", CancellationToken cancellationToken = default)
    {
        string url = $"genre/movie/list?language={Uri.EscapeDataString(language)}";
        return GetAsync<TmdbGenreListResponse>(url, cancellationToken);
    }

    public Task<TmdbConfigurationDto> GetConfigurationAsync(CancellationToken cancellationToken = default) =>
        GetAsync<TmdbConfigurationDto>("configuration", cancellationToken);
}