using MovieAppAPI.Domain.Movies;
using MovieAppAPI.Integrations.Tmdb;
using MovieAppAPI.Integrations.Tmdb.Models;

namespace MovieAppAPI.Services.Movies;

public class MovieService(TmdbApiClient tmdbApiClient) : IMovieService
{
    private readonly TmdbApiClient _tmdbApiClient = tmdbApiClient ?? throw new ArgumentNullException(nameof(tmdbApiClient));
    private readonly SemaphoreSlim _configurationLock = new(1, 1);
    private TmdbConfigurationDto? _cachedConfiguration;

    public async Task<PagedResult<MovieCard>> GetPopularAsync(int page = 1, string language = "pt-BR", string region = "BR", CancellationToken cancellationToken = default)
    {
        var response = await _tmdbApiClient.GetPopularMoviesAsync(page, language, region, cancellationToken);
        return await MapPagedMoviesAsync(response, cancellationToken);
    }

    public async Task<PagedResult<MovieCard>> GetTrendingAsync(string timeWindow = "week", string language = "pt-BR", CancellationToken cancellationToken = default)
    {
        var response = await _tmdbApiClient.GetTrendingMoviesAsync(timeWindow, language, cancellationToken);
        return await MapPagedMoviesAsync(response, cancellationToken);
    }

    public async Task<PagedResult<MovieCard>> SearchAsync(string query, int page = 1, string language = "pt-BR", string region = "BR", bool includeAdult = false, CancellationToken cancellationToken = default)
    {
        var response = await _tmdbApiClient.SearchMoviesAsync(query, page, language, includeAdult, region, cancellationToken);
        return await MapPagedMoviesAsync(response, cancellationToken);
    }

    public async Task<PagedResult<MovieCard>> DiscoverAsync(MovieFilter filter, CancellationToken cancellationToken = default)
    {
        if (filter is null)
            throw new ArgumentNullException(nameof(filter));

        var tmdbFilter = new TmdbMovieFilter
        {
            Page = filter.Page,
            Language = filter.Language,
            Region = filter.Region,
            IncludeAdult = filter.IncludeAdult,
            IncludeVideo = filter.IncludeVideo,
            SortBy = filter.SortBy,
            PrimaryReleaseYear = filter.PrimaryReleaseYear,
            ReleaseDateGte = filter.ReleaseDateGte?.ToString("yyyy-MM-dd"),
            ReleaseDateLte = filter.ReleaseDateLte?.ToString("yyyy-MM-dd"),
            WithGenres = filter.GenreIds.Count != 0 ? string.Join(",", filter.GenreIds) : null
        };

        var response = await _tmdbApiClient.DiscoverMoviesAsync(tmdbFilter, cancellationToken);
        return await MapPagedMoviesAsync(response, cancellationToken);
    }

    public async Task<MovieDetails> GetDetailsAsync(int movieId, string language = "pt-BR", CancellationToken cancellationToken = default)
    {
        var dto = await _tmdbApiClient.GetMovieDetailsAsync(movieId, language, cancellationToken);
        var configuration = await GetConfigurationAsync(cancellationToken);

        return new MovieDetails
        {
            Id = dto.Id,
            Title = dto.Title,
            OriginalTitle = dto.OriginalTitle,
            Overview = dto.Overview,
            ReleaseDate = ParseTmdbDate(dto.ReleaseDate),
            VoteAverage = dto.VoteAverage,
            VoteCount = dto.VoteCount,
            Runtime = dto.Runtime,
            PosterUrl = BuildPosterUrl(dto.PosterPath, configuration),
            BackdropUrl = BuildBackdropUrl(dto.BackdropPath, configuration),
            Genres = [.. dto.Genres.Select(g => new MovieGenre { Id = g.Id, Name = g.Name})]
        };
    }

    public async Task<List<MovieGenre>> GetGenresAsync(string language = "pt-BR", CancellationToken cancellationToken = default)
    {
        var response = await _tmdbApiClient.GetMovieGenresAsync(language, cancellationToken);
        return [.. response.Genres.Select(g => new MovieGenre { Id = g.Id, Name = g.Name }).OrderBy(g => g.Name)];
    }

    private async Task<PagedResult<MovieCard>> MapPagedMoviesAsync(TmdbPagedResponse<TmdbMovieSummaryDto> response, CancellationToken cancellationToken)
    {
        var configuration = await GetConfigurationAsync(cancellationToken);

        return new PagedResult<MovieCard>
        {
            Page = response.Page,
            TotalPages = response.TotalPages,
            TotalResults = response.TotalResults,
            Items = [.. response.Results.Select
            (
                dto => new MovieCard
                {
                    Id = dto.Id,
                    Title = dto.Title,
                    OriginalTitle = dto.OriginalTitle,
                    Overview = dto.Overview,
                    ReleaseDate = ParseTmdbDate(dto.ReleaseDate),
                    VoteAverage = dto.VoteAverage,
                    VoteCount = dto.VoteCount,
                    Popularity = dto.Popularity,
                    PosterUrl = BuildPosterUrl(dto.PosterPath, configuration),
                    BackdropUrl = BuildBackdropUrl(dto.BackdropPath, configuration),
                    GenreIds = dto.GenreIds
                }
            )]
        };
    }

    private async Task<TmdbConfigurationDto> GetConfigurationAsync(CancellationToken cancellationToken)
    {
        if (_cachedConfiguration != null)
            return _cachedConfiguration;

        await _configurationLock.WaitAsync(cancellationToken);

        try
        {
            _cachedConfiguration ??= await _tmdbApiClient.GetConfigurationAsync(cancellationToken);
            return _cachedConfiguration;
        }
        finally
        {
            _configurationLock.Release();
        }
    }

    private static string? BuildPosterUrl(string? posterPath, TmdbConfigurationDto configuration) =>
        BuildImageUrl(posterPath, configuration.Images.SecureBaseUrl, configuration.Images.PosterSizes,"w500");

    private static string? BuildBackdropUrl(string? backdropPath, TmdbConfigurationDto configuration) =>
        BuildImageUrl( backdropPath, configuration.Images.SecureBaseUrl, configuration.Images.BackdropSizes, "w780");

    private static string? BuildImageUrl(string? filePath, string baseUrl, List<string> availableSizes, string preferredSize)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return null;

        if (string.IsNullOrWhiteSpace(baseUrl))
            return null;

        string sizeToUse = preferredSize;

        if (!availableSizes.Contains(preferredSize))
            sizeToUse = availableSizes.FirstOrDefault(s => s != "original") ?? availableSizes.FirstOrDefault() ?? "original";

        return $"{baseUrl}{sizeToUse}{filePath}";
    }

    private DateTime? ParseTmdbDate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        DateTime parsedDate;
        if (DateTime.TryParse(value, out parsedDate))
            return parsedDate;

        return null;
    }
}