using MovieAppAPI.Domain.List;
using MovieAppAPI.Domain.Movies;
using MovieAppSoftware.Controls;
using MovieAppSoftware.Infrastructure;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MovieAppSoftware.Forms;

public partial class HomeForm : Form
{
    private readonly AppServices _services;

    private Label lblPopularEmpty;
    private Label lblTrendingEmpty;
    private Button btnResetHome;

    public HomeForm(AppServices services)
    {
        InitializeComponent();
        _services = services;

        ConfigureLayout();
        ConfigureMovieFlows();
        UpdateUserArea();

        Load += HomeFormLoadResponsive;
        Resize += HomeFormResizeResponsive;
        pnlMain.Resize += PnlMainResizeResponsive;
    }

    private void ConfigureLayout()
    {
        BackColor = UiTheme.Background;
        WindowState = FormWindowState.Maximized;

        lblAppTitle.ForeColor = UiTheme.TextPrimary;
        lblAppTitle.Font = UiTheme.TitleFont;

        lblWelcome.ForeColor = UiTheme.TextPrimary;
        lblWelcome.Font = UiTheme.TitleFont;

        lblPopularSection.ForeColor = UiTheme.TextPrimary;
        lblPopularSection.Font = UiTheme.SubtitleFont;

        lblTrendingSection.ForeColor = UiTheme.TextPrimary;
        lblTrendingSection.Font = UiTheme.SubtitleFont;

        UiHelper.StyleSecondaryButton(btnProfile);
        UiHelper.StyleSecondaryButton(btnMyLists);
        UiHelper.StylePrimaryButton(btnSearch);

        lblAppTitle.Text = "MovieApp";
        lblWelcome.Text = "Descubra os filmes mais populares";
        lblPopularSection.Text = "Populares";
        lblTrendingSection.Text = "Tendências";

        lblPopularEmpty = new()
        {
            Text = "Nenhum filme popular encontrado.",
            ForeColor = Color.Gainsboro,
            Font = new Font("Segoe UI", 11, FontStyle.Italic),
            AutoSize = true,
            Location = new Point(flowPopularMovies.Left, flowPopularMovies.Top + 20),
            Visible = false
        };

        lblTrendingEmpty = new()
        {
            Text = "Nenhuma tendência encontrada.",
            ForeColor = Color.Gainsboro,
            Font = new Font("Segoe UI", 11, FontStyle.Italic),
            AutoSize = true,
            Location = new Point(flowTrendingMovies.Left, flowTrendingMovies.Top + 20),
            Visible = false
        };

        btnResetHome = new()
        {
            Text = "Voltar ao início",
            Size = new Size(140, 32),
            Location = new Point(1100, 90),
            BackColor = Color.FromArgb(50, 50, 62),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Visible = false
        };
        btnResetHome.Click += BtnResetHomeClick;

        pnlMain.Controls.Add(lblPopularEmpty);
        pnlMain.Controls.Add(lblTrendingEmpty);
        pnlMain.Controls.Add(btnResetHome);
    }

    private void ConfigureMovieFlows()
    {
        ConfigureFlow(flowPopularMovies);
        ConfigureFlow(flowTrendingMovies);
    }

    private void ConfigureFlow(FlowLayoutPanel panel)
    {
        panel.FlowDirection = FlowDirection.LeftToRight;
        panel.WrapContents = false;
        panel.AutoScroll = true;
        panel.Padding = new Padding(8);
    }

    private async void HomeFormLoad(object sender, EventArgs e) =>
        await LoadHomeDataAsync();

    private async Task LoadHomeDataAsync()
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            flowPopularMovies.Controls.Clear();
            flowTrendingMovies.Controls.Clear();

            var popularResult = await _services.MovieService.GetPopularAsync();
            var trendingResult = await _services.MovieService.GetTrendingAsync("week");

            foreach (var movie in popularResult.Items)
                AddMovieCard(flowPopularMovies, movie);

            foreach (var movie in trendingResult.Items)
                AddMovieCard(flowTrendingMovies, movie);

            lblPopularSection.Text = "Populares";
            lblTrendingSection.Text = "Tendências";
            btnResetHome.Visible = false;

            UpdateHomeEmptyStates();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Erro ao carregar a tela inicial:\n" + ex.Message,
                "Erro",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void AddMovieCard(FlowLayoutPanel panel, MovieCard movie)
    {
        MovieCardControl card = new()
        {
            Margin = new Padding(12),
            MovieTitle = movie.Title,
            MovieRating = "★ " + movie.VoteAverage.ToString("0.0"),
            MovieYear = movie.ReleaseDate.HasValue ? movie.ReleaseDate.Value.Year.ToString() : "----",
            PosterUrl = movie.PosterUrl,
            Tag = movie
        };

        card.CardClicked += CardCardClicked;
        card.AddToListClicked += CardAddToListClicked;
        panel.Controls.Add(card);
    }

    private void CardCardClicked(object? sender, EventArgs e)
    {
        if (sender is not MovieCardControl card)
            return;

        if (card.Tag is not MovieCard movie)
            return;

        OpenMovieDetails(movie.Id);
    }

    private async void BtnSearch_Click(object sender, EventArgs e) =>
        OpenSearchForm();

    private void OpenMovieDetails(int movieId)
    {
        using MovieDetailsForm detailsForm = new(_services, movieId);
        detailsForm.ShowDialog(this);
    }

    private void OpenSearchForm()
    {
        using SearchForm form = new(_services, string.Empty);
        form.ShowDialog(this);
    }

    private void UpdateUserArea()
    {
        if (_services.UserService.IsAuthenticated)
        {
            var currentUser = _services.UserService.GetCurrentUser();

            btnProfile.Text = "Perfil";
            btnMyLists.Enabled = true;
            lblWelcome.Text = "Olá, " + currentUser.Name + "! Descubra os filmes mais populares";
        }
        else
        {
            btnProfile.Text = "Entrar";
            btnMyLists.Enabled = true;
            lblWelcome.Text = "Descubra os filmes mais populares";
        }
    }

    private void BtnProfileClick(object sender, EventArgs e)
    {
        if (!_services.UserService.IsAuthenticated)
        {
            using LoginForm form = new(_services.UserService);

            if (form.ShowDialog(this) is DialogResult.OK)
                UpdateUserArea();
        }
        else
        {
            using ProfileForm form = new(_services.UserService);
            form.ShowDialog(this);
            UpdateUserArea();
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

        using MyListsForm form = new(_services);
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

        using LoginForm form = new(_services.UserService);

        if (form.ShowDialog(this) is DialogResult.OK)
        {
            UpdateUserArea();
            return true;
        }

        return false;
    }

    private void AddMovieToList(MovieCard movie)
    {
        if (!EnsureAuthenticatedForLists())
            return;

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

    private void UpdateHomeEmptyStates()
    {
        lblPopularEmpty.Visible = flowPopularMovies.Controls.Count is 0;
        lblTrendingEmpty.Visible = flowTrendingMovies.Controls.Count is 0;
    }

    private async void BtnResetHomeClick(object sender, EventArgs e) =>
        await LoadHomeDataAsync();

    private void UpdateResponsiveLayout()
    {
        int rightMargin = 30;

        flowPopularMovies.Width = pnlMain.ClientSize.Width - flowPopularMovies.Left - rightMargin;
        flowTrendingMovies.Width = pnlMain.ClientSize.Width - flowTrendingMovies.Left - rightMargin;

        lblPopularSection.MaximumSize = new Size(flowPopularMovies.Width, 0);
        lblTrendingSection.MaximumSize = new Size(flowTrendingMovies.Width, 0);

        btnResetHome?.Left = flowPopularMovies.Right - btnResetHome.Width;
    }

    private void HomeFormLoadResponsive(object sender, EventArgs e) =>
        UpdateResponsiveLayout();

    private void HomeFormResizeResponsive(object sender, EventArgs e) =>
        UpdateResponsiveLayout();

    private void PnlMainResizeResponsive(object sender, EventArgs e) =>    
        UpdateResponsiveLayout();
}