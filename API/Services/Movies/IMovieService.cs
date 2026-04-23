using MovieAppAPI.Domain.Movies;

namespace MovieAppAPI.Services.Movies;

public interface IMovieService
{
    Task<PagedResult<MovieCard>> GetPopularAsync(int page = 1,string language = "pt-BR", string region = "BR", CancellationToken cancellationToken = default);
    Task<PagedResult<MovieCard>> GetTrendingAsync(string timeWindow = "week", string language = "pt-BR",CancellationToken cancellationToken = default);
    Task<PagedResult<MovieCard>> SearchAsync(string query, int page = 1, string language = "pt-BR", string region = "BR", bool includeAdult = false, CancellationToken cancellationToken = default);
    Task<PagedResult<MovieCard>> DiscoverAsync(MovieFilter filter, CancellationToken cancellationToken = default);
    Task<MovieDetails> GetDetailsAsync(int movieId, string language = "pt-BR", CancellationToken cancellationToken = default);
    Task<List<MovieGenre>> GetGenresAsync(string language = "pt-BR", CancellationToken cancellationToken = default);
}