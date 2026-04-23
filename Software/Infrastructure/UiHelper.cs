using System.Windows.Forms;

namespace MovieAppSoftware.Infrastructure;

public static class UiHelper
{
    public static void StylePrimaryButton(Button button)
    {
        button.BackColor = UiTheme.Primary;
        button.ForeColor = UiTheme.TextPrimary;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.Font = UiTheme.DefaultFont;
    }

    public static void StyleSecondaryButton(Button button)
    {
        button.BackColor = UiTheme.Secondary;
        button.ForeColor = UiTheme.TextPrimary;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.Font = UiTheme.DefaultFont;
    }

    public static void StyleTextBox(TextBox textBox)
    {
        textBox.BackColor = UiTheme.SurfaceAlt;
        textBox.ForeColor = UiTheme.TextPrimary;
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.Font = UiTheme.DefaultFont;
    }

    public static void StyleListBox(ListBox listBox)
    {
        listBox.BackColor = UiTheme.SurfaceAlt;
        listBox.ForeColor = UiTheme.TextPrimary;
        listBox.BorderStyle = BorderStyle.FixedSingle;
        listBox.Font = UiTheme.DefaultFont;
    }

    public static void StyleComboBox(ComboBox comboBox)
    {
        comboBox.BackColor = UiTheme.SurfaceAlt;
        comboBox.ForeColor = UiTheme.TextPrimary;
        comboBox.Font = UiTheme.DefaultFont;
        comboBox.FlatStyle = FlatStyle.Flat;
    }
}