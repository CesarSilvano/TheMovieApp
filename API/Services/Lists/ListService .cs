using MovieAppAPI.Domain.List;

namespace MovieAppAPI.Services.Lists;

public class ListService : IListService
{
    private readonly List<MovieList> _lists;
    private int _nextId;

    public ListService()
    {
        _lists = [];
        _nextId = 1;
    }

    public List<MovieList> GetListsByUser(int userId) =>
        [.. _lists.Where(l => l.OwnerUserId == userId).OrderBy(l => l.Name)];

    public List<MovieList> GetPublicLists() =>
        [.. _lists.Where(l => l.IsPublic).OrderBy(l => l.Name)];

    public MovieList GetListById(int listId) =>
        _lists.FirstOrDefault(l => l.Id == listId);

    public ListOperationResult CreateList(int ownerUserId, string name, string description, bool isPublic)
    {
        ListOperationResult result = new ListOperationResult();

        name = (name ?? string.Empty).Trim();
        description = (description ?? string.Empty).Trim();

        if (ownerUserId <= 0)
        {
            result.Success = false;
            result.Message = "Usuário inválido.";
            return result;
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            result.Success = false;
            result.Message = "Informe o nome da lista.";
            return result;
        }

        MovieList existing = _lists.FirstOrDefault(l => l.OwnerUserId == ownerUserId && string.Equals(l.Name, name, StringComparison.OrdinalIgnoreCase));

        if (existing != null)
        {
            result.Success = false;
            result.Message = "Você já possui uma lista com esse nome.";
            return result;
        }

        MovieList list = new()
        {
            Id = _nextId++,
            OwnerUserId = ownerUserId,
            Name = name,
            Description = description,
            IsPublic = isPublic,
            CreatedAt = DateTime.Now
        };

        _lists.Add(list);

        result.Success = true;
        result.Message = "Lista criada com sucesso.";
        result.List = list;

        return result;
    }

    public ListOperationResult UpdateList(int listId, int ownerUserId, string name, string description, bool isPublic)
    {
        ListOperationResult result = new();
        MovieList list = _lists.FirstOrDefault(l => l.Id == listId && l.OwnerUserId == ownerUserId);

        if (list == null)
        {
            result.Success = false;
            result.Message = "Lista não encontrada.";
            return result;
        }

        name = (name ?? string.Empty).Trim();
        description = (description ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            result.Success = false;
            result.Message = "Informe o nome da lista.";
            return result;
        }

        MovieList duplicate = _lists.FirstOrDefault(l => l.Id != listId && l.OwnerUserId == ownerUserId && string.Equals(l.Name, name, StringComparison.OrdinalIgnoreCase));

        if (duplicate != null)
        {
            result.Success = false;
            result.Message = "Você já possui outra lista com esse nome.";
            return result;
        }

        list.Name = name;
        list.Description = description;
        list.IsPublic = isPublic;

        result.Success = true;
        result.Message = "Lista atualizada com sucesso.";
        result.List = list;

        return result;
    }

    public ListOperationResult DeleteList(int listId, int ownerUserId)
    {
        ListOperationResult result = new();
        MovieList list = _lists.FirstOrDefault(l => l.Id == listId && l.OwnerUserId == ownerUserId);

        if (list == null)
        {
            result.Success = false;
            result.Message = "Lista não encontrada.";
            return result;
        }

        _lists.Remove(list);

        result.Success = true;
        result.Message = "Lista excluída com sucesso.";

        return result;
    }

    public ListOperationResult AddMovieToList(int listId, int ownerUserId, MovieListMovie movie)
    {
        ListOperationResult result = new();

        MovieList list = _lists.FirstOrDefault(l => l.Id == listId && l.OwnerUserId == ownerUserId);

        if (list == null)
        {
            result.Success = false;
            result.Message = "Lista não encontrada.";
            return result;
        }

        if (movie == null || movie.MovieId <= 0)
        {
            result.Success = false;
            result.Message = "Filme inválido.";
            return result;
        }

        MovieListMovie existingMovie = list.Movies.FirstOrDefault(m => m.MovieId == movie.MovieId);

        if (existingMovie != null)
        {
            result.Success = false;
            result.Message = "Esse filme já está na lista.";
            return result;
        }

        list.Movies.Add(movie);

        result.Success = true;
        result.Message = "Filme adicionado à lista com sucesso.";
        result.List = list;

        return result;
    }

    public ListOperationResult RemoveMovieFromList(int listId, int ownerUserId, int movieId)
    {
        ListOperationResult result = new();

        MovieList list = _lists.FirstOrDefault(l => l.Id == listId && l.OwnerUserId == ownerUserId);

        if (list == null)
        {
            result.Success = false;
            result.Message = "Lista não encontrada.";
            return result;
        }

        MovieListMovie movie = list.Movies.FirstOrDefault(m => m.MovieId == movieId);

        if (movie == null)
        {
            result.Success = false;
            result.Message = "Filme não encontrado na lista.";
            return result;
        }

        list.Movies.Remove(movie);

        result.Success = true;
        result.Message = "Filme removido da lista.";
        result.List = list;

        return result;
    }
}