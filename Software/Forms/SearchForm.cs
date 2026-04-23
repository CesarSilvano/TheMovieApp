using MovieAppAPI.Domain.List;
using MovieAppAPI.Domain.Movies;
using MovieAppSoftware.Controls;
using MovieAppSoftware.Infrastructure;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MovieAppSoftware.Forms;

public partial class SearchForm : Form
{
    private readonly AppServices _services;

    public SearchForm(AppServices services, string initialQuery)
    {
        InitializeComponent();
        _services = services;

        txtSearch.Text = initialQuery ?? string.Empty;
        ConfigureForm();
    }

    private void ConfigureForm()
    {
        BackColor = UiTheme.Background;
        UiHelper.StylePrimaryButton(btnSearch);
        UiHelper.StyleSecondaryButton(btnClearFilters);
        UiHelper.StyleSecondaryButton(btnProfile);
        UiHelper.StyleSecondaryButton(btnMyLists);
        UiHelper.StylePrimaryButton(btnClose);

        UiHelper.StyleTextBox(txtSearch);
        UiHelper.StyleComboBox(cmbGenre);
        UiHelper.StyleComboBox(cmbSortBy);

        flowResults.FlowDirection = FlowDirection.LeftToRight;
        flowResults.WrapContents = true;
        flowResults.AutoScroll = true;

        cmbSortBy.Items.Clear();
        cmbSortBy.Items.Add(new ComboBoxItem("Popularidade (maior primeiro)", "popularity.desc"));
        cmbSortBy.Items.Add(new ComboBoxItem("Popularidade (menor primeiro)", "popularity.asc"));
        cmbSortBy.Items.Add(new ComboBoxItem("Nota (maior primeiro)", "vote_average.desc"));
        cmbSortBy.Items.Add(new ComboBoxItem("Nota (menor primeiro)", "vote_average.asc"));
        cmbSortBy.Items.Add(new ComboBoxItem("Lançamento (mais recente)", "primary_release_date.desc"));
        cmbSortBy.Items.Add(new ComboBoxItem("Lançamento (mais antigo)", "primary_release_date.asc"));
        cmbSortBy.SelectedIndex = 0;

        nudYear.Minimum = 1900;
        nudYear.Maximum = 2100;
        nudYear.Value = DateTime.Now.Year;
        chkUseYear.Checked = false;
        nudYear.Enabled = false;
        
        chkUseYear.CheckedChanged += (s, e) => { nudYear.Enabled = chkUseYear.Checked; };
    }

    private async void SearchFormLoad(object sender, EventArgs e)
    {
        await LoadGenresAsync();

        if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            await ExecuteSearchAsync();
    }

    private async Task LoadGenresAsync()
    {
        try
        {
            var genres = await _services.MovieService.GetGenresAsync();

            cmbGenre.Items.Clear();
            cmbGenre.Items.Add(new ComboBoxItem("Todos", null));

            foreach (var genre in genres.OrderBy(g => g.Name))
                cmbGenre.Items.Add(new ComboBoxItem(genre.Name, genre.Id.ToString()));

            cmbGenre.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Erro ao carregar gêneros:\n{ex.Message}",
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private async Task ExecuteSearchAsync()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            flowResults.Controls.Clear();
            lblResultInfo.Text = "Carregando...";

            string query = txtSearch.Text.Trim();
            int? genreId = GetSelectedGenreId();
            int? year = chkUseYear.Checked ? (int)nudYear.Value : null;
            string sortBy = (cmbSortBy.SelectedItem as ComboBoxItem)?.Value ?? "popularity.desc";

            PagedResult<MovieCard> result;

            bool hasStructuredFilters = genreId.HasValue || year.HasValue || !string.IsNullOrWhiteSpace(sortBy);

            if (!string.IsNullOrWhiteSpace(query) && !genreId.HasValue && !year.HasValue)
            {
                result = await _services.MovieService.SearchAsync(query);
            }
            else
            {
                var filter = new MovieFilter
                {
                    Page = 1,
                    SortBy = sortBy
                };

                if (genreId.HasValue)
                    filter.GenreIds.Add(genreId.Value);

                if (year.HasValue)
                    filter.PrimaryReleaseYear = year.Value;

                result = await _services.MovieService.DiscoverAsync(filter);

                if (!string.IsNullOrWhiteSpace(query))
                {
                    result.Items = [.. result.Items
                        .Where(m => (!string.IsNullOrEmpty(m.Title) && m.Title.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                        || (!string.IsNullOrEmpty(m.OriginalTitle) && m.OriginalTitle.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0))];
                }
            }

            foreach (var movie in result.Items)
                AddMovieCard(movie);

            lblResultInfo.Text = $"{result.Items.Count} filme(s) encontrado(s)";
            UpdateSearchEmptyState();
        }
        catch (Exception ex)
        {
            lblResultInfo.Text = "Erro ao buscar filmes";
            MessageBox.Show(
                $"Erro ao buscar filmes:\n{ex.Message}",
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            UpdateSearchEmptyState();
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private int? GetSelectedGenreId()
    {
        if (cmbGenre.SelectedItem is not ComboBoxItem item)
            return null;

        if (string.IsNullOrWhiteSpace(item.Value))
            return null;

        return int.TryParse(item.Value, out int genreId) ? genreId : null;
    }

    private void AddMovieCard(MovieCard movie)
    {
        MovieCardControl card = new MovieCardControl();
        card.Width = 180;
        card.Height = 360;
        card.Margin = new Padding(10);
        card.MovieTitle = movie.Title;
        card.MovieRating = "★ " + movie.VoteAverage.ToString("0.0");
        card.MovieYear = movie.ReleaseDate.HasValue ? movie.ReleaseDate.Value.Year.ToString() : "----";
        card.PosterUrl = movie.PosterUrl;
        card.Tag = movie;

        card.CardClicked += CardCardClicked;
        card.AddToListClicked += CardAddToListClicked;

        flowResults.Controls.Add(card);
    }

    private void CardCardClicked(object sender, EventArgs e)
    {
        if (sender is not MovieCardControl card)
            return;

        if (card.Tag is not MovieCard movie)
            return;

        using MovieDetailsForm form = new MovieDetailsForm(_services, movie.Id);
        form.ShowDialog(this);
    }

    private void CardAddToListClicked(object sender, EventArgs e)
    {
        if (sender is not MovieCardControl card)
            return;

        if (card.Tag is not MovieCard movie)
            return;

        AddMovieToList(movie);
    }

    private async void BtnSearchClick(object sender, EventArgs e) =>
        await ExecuteSearchAsync();

    private void BtnClearFiltersClick(object sender, EventArgs e)
    {
        txtSearch.Clear();

        if (cmbGenre.Items.Count > 0)
            cmbGenre.SelectedIndex = 0;

        cmbSortBy.SelectedIndex = 0;
        chkUseYear.Checked = false;
        flowResults.Controls.Clear();
        lblResultInfo.Text = "Nenhuma busca realizada";
        UpdateSearchEmptyState();
    }

    private async void TxtSearchKeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await ExecuteSearchAsync();
        }
    }


    private bool EnsureAuthenticatedForLists()
    {
        if (_services.UserService.IsAuthenticated)
            return true;

        DialogResult result = MessageBox.Show(
            "Você precisa entrar para usar listas. Deseja fazer login agora?",
            "Listas",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
            return false;

        using LoginForm form = new LoginForm(_services.UserService);
        
        if (form.ShowDialog(this) == DialogResult.OK)
            return true;

        return false;
    }

    private void AddMovieToList(MovieCard movie)
    {
        if (!EnsureAuthenticatedForLists())
            return;

        MovieListMovie listMovie = new MovieListMovie();
        listMovie.MovieId = movie.Id;
        listMovie.Title = movie.Title;
        listMovie.OriginalTitle = movie.OriginalTitle;
        listMovie.PosterUrl = movie.PosterUrl;
        listMovie.ReleaseDate = movie.ReleaseDate;
        listMovie.VoteAverage = movie.VoteAverage;

        using AddToListForm form = new(_services.ListService, _services.UserService, listMovie);
        form.ShowDialog(this);
    }

    private void UpdateSearchEmptyState() =>
        lblEmptyResults.Visible = flowResults.Controls.Count == 0;

    private void BtnCloseClick(object sender, EventArgs e) =>
        Close();

    private void BtnProfileClick(object sender, EventArgs e)
    {
        if (!_services.UserService.IsAuthenticated)
        {
            using LoginForm form = new(_services.UserService);
            form.ShowDialog(this);
        }
        else
        {
            using ProfileForm form = new(_services.UserService);
            form.ShowDialog(this);
        }
    }

    private void BtnMyListsClick(object sender, EventArgs e)
    {
        if (!_services.UserService.IsAuthenticated)
        {
            MessageBox.Show(
                "Faça login para acessar suas listas.",
                "Minhas listas",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        using MyListsForm form = new MyListsForm(_services);
        form.ShowDialog(this);
    }
    
    private class ComboBoxItem(string text, string value)
    {
        public string Text { get; } = text;
        public string Value { get; } = value;

        public override string ToString() => 
            Text;
    }
}