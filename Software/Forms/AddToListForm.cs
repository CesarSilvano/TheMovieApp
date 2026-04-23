using MovieAppAPI.Domain.List;
using MovieAppAPI.Domain.Users;
using MovieAppAPI.Services.Lists;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MovieAppSoftware.Forms;

public class AddToListForm : Form
{
    private readonly IListService _listService;
    private readonly IUserService _userService;
    private readonly MovieListMovie _movie;

    private ComboBox cmbLists;
    private Button btnAdd;
    private Button btnNewList;

    public AddToListForm(IListService listService, IUserService userService, MovieListMovie movie)
    {
        _listService = listService;
        _userService = userService;
        _movie = movie;

        BuildLayout();
        Shown += AddToListFormShown;
    }

    private void BuildLayout()
    {
        Text = "Adicionar à lista";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(420, 250);
        BackColor = Color.FromArgb(18, 18, 24);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        Panel panel = new()
        {
            Size = new Size(340, 170),
            Location = new Point(40, 30),
            BackColor = Color.FromArgb(24, 24, 32)
        };

        Label lblMovie = new()
        {
            Text = _movie.Title,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 20)
        };

        Label lblList = new()
        {
            Text = "Escolha a lista",
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(20, 55)
        };

        cmbLists = new ComboBox()
        {
            Location = new Point(20, 78),
            Size = new Size(290, 25)
        };
        cmbLists.DropDownStyle = ComboBoxStyle.DropDownList;

        btnAdd = new()
        {
            Text = "Adicionar",
            Location = new Point(20, 118),
            Size = new Size(140, 30),
            BackColor = Color.FromArgb(229, 9, 20),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnAdd.Click += BtnAddClick;

        btnNewList = new()
        {
            Text = "Nova lista",
            Location = new Point(170, 118),
            Size = new Size(140, 30),
            BackColor = Color.FromArgb(50, 50, 62),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnNewList.Click += BtnNewListClick;

        panel.Controls.Add(lblMovie);
        panel.Controls.Add(lblList);
        panel.Controls.Add(cmbLists);
        panel.Controls.Add(btnAdd);
        panel.Controls.Add(btnNewList);
        
        Controls.Add(panel);
    }

    private void AddToListFormShown(object sender, EventArgs e) =>
        LoadLists();

    private void LoadLists()
    {
        cmbLists.Items.Clear();
        AppUser user = _userService.GetCurrentUser();
        
        if (user == null)
            return;

        System.Collections.Generic.List<MovieList> lists = _listService.GetListsByUser(user.Id);

        foreach (MovieList list in lists)
            cmbLists.Items.Add(new ComboItem(list.Id, list.Name));

        if (cmbLists.Items.Count > 0)
            cmbLists.SelectedIndex = 0;
    }

    private void BtnAddClick(object sender, EventArgs e)
    {
        AppUser user = _userService.GetCurrentUser();

        if (user == null)
        {
            MessageBox.Show("Faça login para usar listas.", "Listas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (cmbLists.SelectedItem is not ComboItem item)
        {
            MessageBox.Show("Crie uma lista antes de adicionar filmes.", "Listas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ListOperationResult result = _listService.AddMovieToList(item.Id, user.Id, _movie);

        MessageBox.Show(
            result.Message,
            "Listas",
            MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (result.Success)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private void BtnNewListClick(object sender, EventArgs e)
    {
        AppUser user = _userService.GetCurrentUser();
        
        if (user == null)
            return;

        using CreateEditListForm form = new("Nova lista");
        
        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        ListOperationResult result = _listService.CreateList
        (
            user.Id,
            form.ListNameValue,
            form.DescriptionValue,
            form.IsPublicValue
        );

        MessageBox.Show
        (
            result.Message,
            "Listas",
            MessageBoxButtons.OK,
            result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning
        );

        if (result.Success)
        {
            LoadLists();

            for (int i = 0; i < cmbLists.Items.Count; i++)
            {
                if (cmbLists.Items[i] is ComboItem item && item.Id == result.List.Id)
                {
                    cmbLists.SelectedIndex = i;
                    break;
                }
            }
        }
    }

    private class ComboItem(int id, string text)
    {
        public int Id { get; private set; } = id;
        public string TextValue { get; private set; } = text;

        public override string ToString() => 
            TextValue;
    }
}