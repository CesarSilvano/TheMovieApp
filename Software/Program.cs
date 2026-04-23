using MovieAppAPI.Domain.Users;
using MovieAppAPI.Integrations.Tmdb;
using MovieAppAPI.Services.Lists;
using MovieAppAPI.Services.Movies;
using MovieAppSoftware.Forms;
using MovieAppSoftware.Infrastructure;
using Software.Infrastructure;
using System;
using System.Windows.Forms;

namespace MovieAppSoftware;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        string bearerToken = Properties.Settings.Default.TmdbBearerToken;
        var tmdbClient = new TmdbApiClient(bearerToken);

        IMovieService movieService = new MovieService(tmdbClient);
        IUserService userService = new UserService();
        IListService listService = new ListService();
        AppServices appServices = new(movieService, userService, listService);

        DemoDataSeeder demoSeeder = new DemoDataSeeder(appServices);
        demoSeeder.SeedAsync().GetAwaiter().GetResult();

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new HomeForm(appServices));
    }
}