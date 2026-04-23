using MovieAppAPI.Domain.List;
using MovieAppSoftware.Infrastructure;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MovieAppSoftware.Forms;

public partial class MovieDetailsForm : Form
{
    private readonly AppServices _services;
    private readonly int _movieId;

    public MovieDetailsForm(AppServices services, int movieId)
    {
        InitializeComponent();
        _services = services;
        _movieId = movieId;
    }

    private async void MovieDetailsFormLoad(object sender, EventArgs e) =>
        await LoadMovieAsync();

    private async Task LoadMovieAsync()
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            var movie = await _services.MovieService.GetDetailsAsync(_movieId);

            lblTitle.Text = movie.Title;
            lblOriginalTitle.Text = string.IsNullOrWhiteSpace(movie.OriginalTitle) ? "-" : movie.OriginalTitle;

            lblRatingValue.Text = movie.VoteAverage.ToString("0.0");
            lblReleaseDateValue.Text = movie.ReleaseDate?.ToString("dd/MM/yyyy") ?? "-";
            lblRuntimeValue.Text = movie.Runtime.HasValue ? $"{movie.Runtime} min" : "-";
            lblGenresValue.Text = movie.Genres.Any() ? string.Join(", ", movie.Genres.Select(g => g.Name)) : "-";

            rtbOverview.Text = string.IsNullOrWhiteSpace(movie.Overview) ? "Sinopse não disponível." : movie.Overview;

            btnAddToList.Enabled = _services.UserService.IsAuthenticated;
            btnAddToList.Text = _services.UserService.IsAuthenticated ? "Adicionar à lista" : "Faça login para listar";

            try
            {
                if (!string.IsNullOrWhiteSpace(movie.PosterUrl))
                    picPoster.LoadAsync(movie.PosterUrl);
                else
                    picPoster.Image = null;
            }
            catch
            {
                picPoster.Image = null;
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(movie.BackdropUrl))
                    picBackdrop.LoadAsync(movie.BackdropUrl);
                else
                    picBackdrop.Image = null;
            }
            catch
            {
                picBackdrop.Image = null;
            }

            Text = $"Detalhes - {movie.Title}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Erro ao carregar detalhes do filme:\n{ex.Message}",
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            Close();
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private async void BtnAddToListClick(object sender, EventArgs e)
    {
        if (!_services.UserService.IsAuthenticated)
        {
            MessageBox.Show("Faça login para adicionar filmes às suas listas.", "Listas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            var movie = await _services.MovieService.GetDetailsAsync(_movieId);

            MovieListMovie listMovie = new()
            {
                MovieId = movie.Id,
                Title = movie.Title,
                OriginalTitle = movie.OriginalTitle,
                PosterUrl = movie.PosterUrl,
                ReleaseDate = movie.ReleaseDate,
                VoteAverage = movie.VoteAverage
            };

            using AddToListForm form = new(_services.ListService, _services.UserService, listMovie);
            form.ShowDialog(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erro ao adicionar filme à lista:\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnBackClick(object sender, EventArgs e) =>
        Close();
}