using MovieAppAPI.Domain.List;

namespace MovieAppAPI.Services.Lists;

public interface IListService
{
    List<MovieList> GetListsByUser(int userId);
    List<MovieList> GetPublicLists();
    MovieList GetListById(int listId);

    ListOperationResult CreateList(int ownerUserId, string name, string description, bool isPublic);
    ListOperationResult UpdateList(int listId, int ownerUserId, string name, string description, bool isPublic);
    ListOperationResult DeleteList(int listId, int ownerUserId);

    ListOperationResult AddMovieToList(int listId, int ownerUserId, MovieListMovie movie);
    ListOperationResult RemoveMovieFromList(int listId, int ownerUserId, int movieId);
}