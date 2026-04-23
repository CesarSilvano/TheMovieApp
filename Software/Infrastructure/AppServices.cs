using MovieAppAPI.Domain.Users;
using MovieAppAPI.Services.Lists;
using MovieAppAPI.Services.Movies;

namespace MovieAppSoftware.Infrastructure;

public class AppServices(IMovieService movieService, IUserService userService, IListService listService)
{
    public IMovieService MovieService { get; private set; } = movieService;
    public IUserService UserService { get; private set; } = userService;
    public IListService ListService { get; private set; } = listService;
}