using MovieAppAPI.Domain.List;
using MovieAppAPI.Domain.Movies;
using MovieAppAPI.Domain.Users;
using MovieAppAPI.Services.Lists;
using MovieAppAPI.Services.Movies;
using MovieAppSoftware.Infrastructure;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Software.Infrastructure;

public class DemoDataSeeder(AppServices services)
{
    private readonly AppServices _services = services;
    private readonly Dictionary<string, MovieListMovie> _movieCache = new(StringComparer.OrdinalIgnoreCase);

    public async Task SeedAsync()
    {
        AppUser user1 = CreateUser("Lara Martins", "lara.demo@movieapp.com", "123456");
        AppUser user2 = CreateUser("Bruno Azevedo", "bruno.demo@movieapp.com", "123456");
        AppUser user3 = CreateUser("Camila Torres", "camila.demo@movieapp.com", "123456");

        await CreateListWithMoviesAsync(
            user1.Id,
            "Favoritos da Lara",
            "Filmes que a Lara mais gosta de rever.",
            true,
            new string[]
            {
                    "Interstellar",
                    "La La Land",
                    "Pride and Prejudice"
            });

        await CreateListWithMoviesAsync(
            user1.Id,
            "Sessão Leve",
            "Filmes mais tranquilos para ver no fim do dia.",
            false,
            new string[]
            {
                    "Little Women",
                    "Mamma Mia!",
                    "Enchanted"
            });

        await CreateListWithMoviesAsync(
            user1.Id,
            "Sci-Fi de Sábado",
            "Uma seleção de ficção científica para maratonar no sábado.",
            false,
            new string[]
            {
                    "Arrival",
                    "The Martian",
                    "Blade Runner 2049"
            });

        await CreateListWithMoviesAsync(
            user2.Id,
            "Ação sem Pausa",
            "A lista pública do Bruno para quem gosta de adrenalina.",
            true,
            new string[]
            {
                    "John Wick",
                    "Mad Max: Fury Road",
                    "Gladiator"
            });

        await CreateListWithMoviesAsync(
            user2.Id,
            "Suspense da Noite",
            "Filmes para ver à noite com clima mais tenso.",
            false,
            new string[]
            {
                    "Prisoners",
                    "Se7en",
                    "Shutter Island"
            });

        await CreateListWithMoviesAsync(
            user2.Id,
            "Clássicos de Aventura",
            "Alguns filmes de aventura que o Bruno curte bastante.",
            false,
            new string[]
            {
                    "Indiana Jones and the Last Crusade",
                    "Jurassic Park",
                    "Pirates of the Caribbean: The Curse of the Black Pearl"
            });

        await CreateListWithMoviesAsync(
            user3.Id,
            "Favoritos da Camila",
            "A lista pública da Camila com filmes que ela recomenda.",
            true,
            new string[]
            {
                    "The Devil Wears Prada",
                    "Barbie",
                    "Legally Blonde"
            });

        await CreateListWithMoviesAsync(
            user3.Id,
            "Premiados",
            "Filmes conhecidos por prêmios e reconhecimento.",
            false,
            new string[]
            {
                    "Parasite",
                    "Oppenheimer",
                    "The Shape of Water"
            });

        await CreateListWithMoviesAsync(
            user3.Id,
            "Fantasia e Emoção",
            "Filmes com fantasia e apelo emocional.",
            false,
            new string[]
            {
                    "Harry Potter and the Sorcerer's Stone",
                    "The Chronicles of Narnia: The Lion, the Witch and the Wardrobe",
                    "The Princess Bride"
            });

        _services.UserService.Logout();
    }

    private AppUser CreateUser(string name, string email, string password)
    {
        AuthResult result = _services.UserService.Register(name, email, password, password);

        if (!result.Success || result.User == null)
        {
            throw new InvalidOperationException(
                "Erro ao criar usuário demo '" + email + "': " + result.Message);
        }

        _services.UserService.Logout();
        return result.User;
    }

    private async Task CreateListWithMoviesAsync(
        int ownerUserId,
        string listName,
        string description,
        bool isPublic,
        string[] movieTitles)
    {
        ListOperationResult createResult = _services.ListService.CreateList(
            ownerUserId,
            listName,
            description,
            isPublic);

        if (!createResult.Success || createResult.List == null)
        {
            throw new InvalidOperationException(
                "Erro ao criar lista demo '" + listName + "': " + createResult.Message);
        }

        for (int i = 0; i < movieTitles.Length; i++)
        {
            MovieListMovie movie = await FindMovieAsync(movieTitles[i]);

            if (movie == null)
                continue;

            MovieListMovie movieCopy = new MovieListMovie();
            movieCopy.MovieId = movie.MovieId;
            movieCopy.Title = movie.Title;
            movieCopy.OriginalTitle = movie.OriginalTitle;
            movieCopy.PosterUrl = movie.PosterUrl;
            movieCopy.ReleaseDate = movie.ReleaseDate;
            movieCopy.VoteAverage = movie.VoteAverage;

            _services.ListService.AddMovieToList(createResult.List.Id, ownerUserId, movieCopy);
        }
    }

    private async Task<MovieListMovie> FindMovieAsync(string title)
    {
        if (_movieCache.ContainsKey(title))
            return _movieCache[title];

        PagedResult<MovieCard> result = await _services.MovieService.SearchAsync(title);

        if (result == null || result.Items == null || result.Items.Count == 0)
            return null;

        MovieCard firstMovie = result.Items[0];

        MovieListMovie listMovie = new MovieListMovie();
        listMovie.MovieId = firstMovie.Id;
        listMovie.Title = firstMovie.Title;
        listMovie.OriginalTitle = firstMovie.OriginalTitle;
        listMovie.PosterUrl = firstMovie.PosterUrl;
        listMovie.ReleaseDate = firstMovie.ReleaseDate;
        listMovie.VoteAverage = firstMovie.VoteAverage;

        _movieCache[title] = listMovie;
        return listMovie;
    }
}