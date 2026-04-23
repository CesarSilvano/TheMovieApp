using System;
using System.Windows.Forms;

namespace MovieAppSoftware.Controls;

public partial class MovieCardControl : UserControl
{
    public MovieCardControl() =>
        InitializeComponent();

    public string MovieTitle
    {
        get { return lblTitle.Text; }
        set { lblTitle.Text = value; }
    }

    public string MovieRating
    {
        get { return lblRating.Text; }
        set { lblRating.Text = value; }
    }

    public string MovieYear
    {
        get { return lblYear.Text; }
        set { lblYear.Text = value; }
    }

    public string PosterUrl
    {
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                picPoster.Image = null;
                return;
            }

            try
            {
                picPoster.LoadAsync(value);
            }
            catch
            {
                picPoster.Image = null;
            }
        }
    }

    public event EventHandler CardClicked;
    public event EventHandler AddToListClicked;

    private void OnAnyPartClicked(object sender, EventArgs e) =>
        CardClicked?.Invoke(this, e);

    private void BtnAddToListClick(object sender, EventArgs e) =>
        AddToListClicked?.Invoke(this, e);
}
