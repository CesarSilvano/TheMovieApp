using MovieAppAPI.Domain.Users;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MovieAppSoftware.Forms;

public class LoginForm : Form
{
    private readonly IUserService _userService;

    private TextBox txtEmail;
    private TextBox txtPassword;
    private Button btnLogin;
    private Button btnRegister;

    public LoginForm(IUserService userService)
    {
        _userService = userService;
        BuildLayout();
    }

    private void BuildLayout()
    {
        Text = "Login";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(420, 280);
        BackColor = Color.FromArgb(18, 18, 24);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Panel panel = new()
        {
            Size = new Size(360, 220),
            Location = new Point(30, 25),
            BackColor = Color.FromArgb(24, 24, 32)
        };

        Label lblTitle = new()
        {
            Text = "Entrar",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 15)
        };

        Label lblEmail = CreateLabel("E-mail", 20, 65);
        txtEmail = CreateTextBox(20, 90, 320);

        Label lblPassword = CreateLabel("Senha", 20, 125);
        txtPassword = CreateTextBox(20, 150, 320);
        txtPassword.UseSystemPasswordChar = true;

        btnLogin = CreateButton("Entrar", 20, 185, 150, Color.FromArgb(229, 9, 20));
        btnLogin.Click += BtnLoginClick;

        btnRegister = CreateButton("Criar conta", 190, 185, 150, Color.FromArgb(50, 50, 62));
        btnRegister.Click += BtnRegisterClick;

        panel.Controls.Add(lblTitle);
        panel.Controls.Add(lblEmail);
        panel.Controls.Add(txtEmail);
        panel.Controls.Add(lblPassword);
        panel.Controls.Add(txtPassword);
        panel.Controls.Add(btnLogin);
        panel.Controls.Add(btnRegister);

        Controls.Add(panel);

        AcceptButton = btnLogin;
    }

    private void BtnLoginClick(object sender, EventArgs e)
    {
        AuthResult result = _userService.Login(txtEmail.Text.Trim(), txtPassword.Text);

        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void BtnRegisterClick(object sender, EventArgs e)
    {
        using RegisterForm form = new(_userService);

        if (form.ShowDialog(this) is DialogResult.OK)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private Label CreateLabel(string text, int x, int y) =>
        new()
        {
            Text = text,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Regular),
            AutoSize = true,
            Location = new Point(x, y)
        };

    private TextBox CreateTextBox(int x, int y, int width) =>
        new()
        {
            Location = new Point(x, y),
            Size = new Size(width, 25),
            BackColor = Color.FromArgb(40, 40, 52),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

    private Button CreateButton(string text, int x, int y, int width, Color backColor) =>
        new()
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, 32),
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
}