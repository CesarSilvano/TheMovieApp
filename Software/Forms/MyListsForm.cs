using MovieAppAPI.Domain.List;
using MovieAppSoftware.Infrastructure;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MovieAppSoftware.Forms;

public class MyListsForm : Form
{
    private readonly AppServices _services;

    private TabControl tabs;
    private TabPage tabMyLists;
    private TabPage tabPublicLists;

    private ListBox lstMyLists;
    private ListBox lstMyMovies;
    private Label lblMyListInfo;

    private ListBox lstPublicLists;
    private ListBox lstPublicMovies;
    private Label lblPublicListInfo;

    private Label lblMyListsEmpty;
    private Label lblMyMoviesEmpty;
    private Label lblPublicListsEmpty;
    private Label lblPublicMoviesEmpty;

    private Button btnCreateList;
    private Button btnEditList;
    private Button btnDeleteList;
    private Button btnRemoveMovie;
    private Button btnOpenMyMovie;
    private Button btnOpenPublicMovie;

    public MyListsForm(AppServices services)
    {
        _services = services;

        BuildLayout();
        Shown += MyListsFormShown;
    }

    private void BuildLayout()
    {
        Text = "Minhas Listas";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1100, 700);
        BackColor = UiTheme.Background;

        Panel pnlTop = new()
        {
            Dock = DockStyle.Top,
            Height = 60,
            BackColor = UiTheme.Surface
        };

        Label lblTitle = new()
        {
            Text = "Minhas Listas",
            ForeColor = UiTheme.TextPrimary,
            Font = UiTheme.TitleFont,
            AutoSize = true,
            Location = new Point(20, 12)
        };

        Button btnClose = new()
        {
            Text = "Fechar",
            Size = new Size(90, 32),
            Location = new Point(980, 14)
        };
        UiHelper.StylePrimaryButton(btnClose);
        btnClose.Click += (s, e) => Close();

        pnlTop.Controls.Add(lblTitle);
        pnlTop.Controls.Add(btnClose);
        Controls.Add(pnlTop);

        tabs = new()
        {
            Location = new Point(20, 80),
            Size = new Size(1060, 600),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Font = UiTheme.DefaultFont
        };

        tabMyLists = new TabPage("Minhas listas");
        tabPublicLists = new TabPage("Listas públicas");

        tabMyLists.BackColor = UiTheme.Background;
        tabPublicLists.BackColor = UiTheme.Background;

        BuildMyListsTab(tabMyLists);
        BuildPublicListsTab(tabPublicLists);

        tabs.TabPages.Add(tabMyLists);
        tabs.TabPages.Add(tabPublicLists);

        Controls.Add(tabs);
    }

    private void BuildMyListsTab(TabPage page)
    {
        lstMyLists = new()
        {
            Location = new Point(20, 20),
            Size = new Size(300, 420)
        };

        lstMyLists.SelectedIndexChanged += LstMyListsSelectedIndexChanged;
        UiHelper.StyleListBox(lstMyLists);

        lblMyListsEmpty = new Label
        {
            Text = "Você ainda não criou nenhuma lista.",
            ForeColor = UiTheme.TextSecondary,
            Font = UiTheme.DefaultFont,
            AutoSize = true,
            Location = new Point(20, 20),
            Visible = false
        };

        btnCreateList = CreateButton("Nova lista", 20, 460, 95, UiTheme.Primary);
        btnEditList = CreateButton("Editar", 125, 460, 95, UiTheme.Secondary);
        btnDeleteList = CreateButton("Excluir", 230, 460, 95, UiTheme.Secondary);

        btnCreateList.Click += BtnCreateListClick;
        btnEditList.Click += BtnEditListClick;
        btnDeleteList.Click += BtnDeleteListClick;

        lblMyListInfo = new Label
        {
            ForeColor = UiTheme.TextPrimary,
            Font = UiTheme.DefaultFont,
            Location = new Point(350, 20),
            Size = new Size(660, 60),
            Text = "Selecione uma lista."
        };

        lstMyMovies = new ListBox
        {
            Location = new Point(350, 95),
            Size = new Size(660, 345)
        };
        lstMyMovies.DoubleClick += LstMyMoviesDoubleClick;
        UiHelper.StyleListBox(lstMyMovies);

        lblMyMoviesEmpty = new Label
        {
            Text = "Nenhum filme nesta lista.",
            ForeColor = UiTheme.TextSecondary,
            Font = UiTheme.DefaultFont,
            AutoSize = true,
            Location = new Point(350, 95),
            Visible = false
        };

        btnRemoveMovie = CreateButton("Remover filme", 350, 460, 150, UiTheme.Secondary);
        btnOpenMyMovie = CreateButton("Abrir detalhes", 510, 460, 150, UiTheme.Secondary);

        btnRemoveMovie.Click += BtnRemoveMovieClick;
        btnOpenMyMovie.Click += BtnOpenMyMovieClick;

        page.Controls.Add(lstMyLists);
        page.Controls.Add(lblMyListsEmpty);
        page.Controls.Add(btnCreateList);
        page.Controls.Add(btnEditList);
        page.Controls.Add(btnDeleteList);
        page.Controls.Add(lblMyListInfo);
        page.Controls.Add(lstMyMovies);
        page.Controls.Add(lblMyMoviesEmpty);
        page.Controls.Add(btnRemoveMovie);
        page.Controls.Add(btnOpenMyMovie);
    }

    private void BuildPublicListsTab(TabPage page)
    {
        lstPublicLists = new ListBox
        {
            Location = new Point(20, 20),
            Size = new Size(300, 420)
        };
        lstPublicLists.SelectedIndexChanged += LstPublicListsSelectedIndexChanged;
        UiHelper.StyleListBox(lstPublicLists);

        lblPublicListsEmpty = new Label
        {
            Text = "Nenhuma lista pública disponível.",
            ForeColor = UiTheme.TextSecondary,
            Font = UiTheme.DefaultFont,
            AutoSize = true,
            Location = new Point(20, 20),
            Visible = false
        };

        lblPublicListInfo = new Label
        {
            ForeColor = UiTheme.TextPrimary,
            Font = UiTheme.DefaultFont,
            Location = new Point(350, 20),
            Size = new Size(660, 60),
            Text = "Selecione uma lista pública."
        };

        lstPublicMovies = new ListBox
        {
            Location = new Point(350, 95),
            Size = new Size(660, 345)
        };
        lstPublicMovies.DoubleClick += LstPublicMoviesDoubleClick;
        UiHelper.StyleListBox(lstPublicMovies);

        lblPublicMoviesEmpty = new Label
        {
            Text = "Nenhum filme nesta lista pública.",
            ForeColor = UiTheme.TextSecondary,
            Font = UiTheme.DefaultFont,
            AutoSize = true,
            Location = new Point(350, 95),
            Visible = false
        };

        btnOpenPublicMovie = CreateButton("Abrir detalhes", 350, 460, 150, UiTheme.Secondary);
        btnOpenPublicMovie.Click += BtnOpenPublicMovieClick;

        page.Controls.Add(lstPublicLists);
        page.Controls.Add(lblPublicListsEmpty);
        page.Controls.Add(lblPublicListInfo);
        page.Controls.Add(lstPublicMovies);
        page.Controls.Add(lblPublicMoviesEmpty);
        page.Controls.Add(btnOpenPublicMovie);
    }

    private void MyListsFormShown(object sender, EventArgs e)
    {
        lstMyLists.DisplayMember = "Name";
        lstPublicLists.DisplayMember = "Name";

        LoadAllData();
    }

    private void LoadAllData()
    {
        LoadMyLists();
        LoadPublicLists();
    }

    private void LoadMyLists()
    {
        lstMyMovies.Items.Clear();
        lblMyListInfo.Text = "Selecione uma lista.";

        var user = _services.UserService.GetCurrentUser();
        
        if (user is null)
        {
            lstMyLists.DataSource = null;
            UpdateListEmptyStates();
            return;
        }

        var lists = _services.ListService.GetListsByUser(user.Id);
        lstMyLists.DataSource = lists;

        if (lists.Count == 0)
            lblMyListInfo.Text = "Você ainda não criou listas. Clique em \"Nova lista\" para começar.";

        UpdateListEmptyStates();
    }

    private void LoadPublicLists()
    {
        lstPublicMovies.Items.Clear();
        lblPublicListInfo.Text = "Selecione uma lista pública.";

        var lists = _services.ListService.GetPublicLists();

        lstPublicLists.DataSource = null;
        lstPublicLists.DataSource = lists;

        if (lists.Count == 0)
            lblPublicListInfo.Text = "Nenhuma lista pública disponível no momento.";

        UpdateListEmptyStates();
    }

    private void LstMyListsSelectedIndexChanged(object sender, EventArgs e)
    {
        lstMyMovies.Items.Clear();

        if (lstMyLists.SelectedItem is not MovieList list)
        {
            UpdateListEmptyStates();
            return;
        }

        string visibility = list.IsPublic ? "Pública" : "Privada";
        lblMyListInfo.Text = list.Name + " | " + visibility + Environment.NewLine + list.Description;

        foreach (MovieListMovie movie in list.Movies.OrderBy(m => m.Title))
        {
            string year = movie.ReleaseDate.HasValue ? movie.ReleaseDate.Value.Year.ToString() : "----";
            lstMyMovies.Items.Add(new MovieListMovieItem(
                movie.MovieId,
                movie.Title + " (" + year + ") - Nota " + movie.VoteAverage.ToString("0.0")));
        }

        UpdateListEmptyStates();
    }

    private void LstPublicListsSelectedIndexChanged(object sender, EventArgs e)
    {
        lstPublicMovies.Items.Clear();

        if (lstPublicLists.SelectedItem is not MovieList list)
        {
            UpdateListEmptyStates();
            return;
        }

        lblPublicListInfo.Text = list.Name + Environment.NewLine + list.Description;

        foreach (MovieListMovie movie in list.Movies.OrderBy(m => m.Title))
        {
            string year = movie.ReleaseDate.HasValue ? movie.ReleaseDate.Value.Year.ToString() : "----";
            lstPublicMovies.Items.Add(new MovieListMovieItem(
                movie.MovieId,
                movie.Title + " (" + year + ") - Nota " + movie.VoteAverage.ToString("0.0")));
        }

        UpdateListEmptyStates();
    }

    private void BtnCreateListClick(object sender, EventArgs e)
    {
        var user = _services.UserService.GetCurrentUser();
        
        if (user == null)
        {
            MessageBox.Show("Nenhum usuário autenticado.", "Listas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using CreateEditListForm form = new("Nova lista");
        
        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        var result = _services.ListService.CreateList(
            user.Id,
            form.ListNameValue,
            form.DescriptionValue,
            form.IsPublicValue);

        MessageBox.Show(
            result.Message,
            "Listas",
            MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (result.Success)
        {
            LoadMyLists();
            LoadPublicLists();
            SelectMyList(result.List.Id);
        }
    }

    private void BtnEditListClick(object sender, EventArgs e)
    {
        var user = _services.UserService.GetCurrentUser();

        if (user == null || lstMyLists.SelectedItem is not MovieList list)
        {
            MessageBox.Show("Selecione uma lista.", "Listas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using CreateEditListForm form = new CreateEditListForm("Editar lista");
        form.ListNameValue = list.Name;
        form.DescriptionValue = list.Description;
        form.IsPublicValue = list.IsPublic;

        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        var result = _services.ListService.UpdateList(
            list.Id,
            user.Id,
            form.ListNameValue,
            form.DescriptionValue,
            form.IsPublicValue);

        MessageBox.Show(
            result.Message,
            "Listas",
            MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (result.Success)
        {
            LoadMyLists();
            LoadPublicLists();
            SelectMyList(list.Id);
        }
    }

    private void BtnDeleteListClick(object sender, EventArgs e)
    {
        var user = _services.UserService.GetCurrentUser();

        if (user == null || lstMyLists.SelectedItem is not MovieList list)
        {
            MessageBox.Show("Selecione uma lista.", "Listas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            "Deseja excluir esta lista?",
            "Listas",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
            return;

        var result = _services.ListService.DeleteList(list.Id, user.Id);

        MessageBox.Show(
            result.Message,
            "Listas",
            MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (result.Success)
        {
            LoadMyLists();
            LoadPublicLists();
        }
    }

    private void BtnRemoveMovieClick(object sender, EventArgs e)
    {
        var user = _services.UserService.GetCurrentUser();

        if (user == null || lstMyLists.SelectedItem is not MovieList list || lstMyMovies.SelectedItem is not MovieListMovieItem movieItem)
        {
            MessageBox.Show("Selecione uma lista e um filme.", "Listas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var result = _services.ListService.RemoveMovieFromList(list.Id, user.Id, movieItem.MovieId);

        MessageBox.Show(
            result.Message,
            "Listas",
            MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (result.Success)
        {
            LoadMyLists();
            LoadPublicLists();
            SelectMyList(list.Id);
        }
    }

    private void BtnOpenMyMovieClick(object sender, EventArgs e)
    {
        if (lstMyMovies.SelectedItem is not MovieListMovieItem movieItem)
        {
            MessageBox.Show("Selecione um filme.", "Listas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        OpenMovieDetails(movieItem.MovieId);
    }

    private void BtnOpenPublicMovieClick(object sender, EventArgs e)
    {
        if (lstPublicMovies.SelectedItem is not MovieListMovieItem movieItem)
        {
            MessageBox.Show("Selecione um filme.", "Listas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        OpenMovieDetails(movieItem.MovieId);
    }

    private void LstMyMoviesDoubleClick(object sender, EventArgs e)
    {
        if (lstMyMovies.SelectedItem is MovieListMovieItem movieItem)
        {
            OpenMovieDetails(movieItem.MovieId);
        }
    }

    private void LstPublicMoviesDoubleClick(object sender, EventArgs e)
    {
        if (lstPublicMovies.SelectedItem is MovieListMovieItem movieItem)
            OpenMovieDetails(movieItem.MovieId);
    }

    private void OpenMovieDetails(int movieId)
    {
        using MovieDetailsForm form = new MovieDetailsForm(_services, movieId);
        form.ShowDialog(this);
    }

    private void SelectMyList(int listId)
    {
        for (int i = 0; i < lstMyLists.Items.Count; i++)
        {
            if (lstMyLists.Items[i] is MovieList list && list.Id == listId)
            {
                lstMyLists.SelectedIndex = i;
                break;
            }
        }
    }

    private void UpdateListEmptyStates()
    {
        bool hasMyLists = lstMyLists.Items.Count > 0;
        bool hasPublicLists = lstPublicLists.Items.Count > 0;
        bool hasMyMovies = lstMyMovies.Items.Count > 0;
        bool hasPublicMovies = lstPublicMovies.Items.Count > 0;

        lstMyLists.Visible = hasMyLists;
        lblMyListsEmpty.Visible = !hasMyLists;

        lstPublicLists.Visible = hasPublicLists;
        lblPublicListsEmpty.Visible = !hasPublicLists;

        lstMyMovies.Visible = hasMyMovies;
        lblMyMoviesEmpty.Visible = !hasMyMovies;

        lstPublicMovies.Visible = hasPublicMovies;
        lblPublicMoviesEmpty.Visible = !hasPublicMovies;

        btnEditList.Enabled = hasMyLists;
        btnDeleteList.Enabled = hasMyLists;
        btnRemoveMovie.Enabled = hasMyMovies;
        btnOpenMyMovie.Enabled = hasMyMovies;
        btnOpenPublicMovie.Enabled = hasPublicMovies;
    }

    private Button CreateButton(string text, int x, int y, int width, Color backColor)
    {
        Button button = new Button();
        button.Text = text;
        button.Location = new Point(x, y);
        button.Size = new Size(width, 32);
        button.BackColor = backColor;
        button.ForeColor = UiTheme.TextPrimary;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    private class MovieListMovieItem(int movieId, string text)
    {
        public int MovieId { get; private set; } = movieId;
        public string TextValue { get; private set; } = text;

        public override string ToString() => 
            TextValue;
    }
}