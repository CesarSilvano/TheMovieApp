using MovieAppAPI.Domain.Users;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MovieAppSoftware.Forms;

public class RegisterForm : Form
{
    private readonly IUserService _userService;

    private TextBox txtName;
    private TextBox txtEmail;
    private TextBox txtPassword;
    private TextBox txtConfirmPassword;
    private Button btnRegister;

    public RegisterForm(IUserService userService)
    {
        _userService = userService;
        BuildLayout();
    }

    private void BuildLayout()
    {
        Text = "Cadastro";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(460, 400);
        BackColor = Color.FromArgb(18, 18, 24);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Panel panel = new()
        {
            Size = new Size(390, 345),
            Location = new Point(35, 25),
            BackColor = Color.FromArgb(24, 24, 32)
        };

        Label lblTitle = new()
        {
            Text = "Criar conta",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 15)
        };

        Label lblName = CreateLabel("Nome", 20, 65);
        txtName = CreateTextBox(20, 90, 340);

        Label lblEmail = CreateLabel("E-mail", 20, 125);
        txtEmail = CreateTextBox(20, 150, 340);

        Label lblPassword = CreateLabel("Senha", 20, 185);
        txtPassword = CreateTextBox(20, 210, 340);
        txtPassword.UseSystemPasswordChar = true;

        Label lblConfirmPassword = CreateLabel("Confirmar senha", 20, 245);
        txtConfirmPassword = CreateTextBox(20, 270, 340);
        txtConfirmPassword.UseSystemPasswordChar = true;

        btnRegister = CreateButton("Cadastrar", 20, 305, 340, Color.FromArgb(229, 9, 20));
        btnRegister.Click += BtnRegisterClick;

        panel.Controls.Add(lblTitle);
        panel.Controls.Add(lblName);
        panel.Controls.Add(txtName);
        panel.Controls.Add(lblEmail);
        panel.Controls.Add(txtEmail);
        panel.Controls.Add(lblPassword);
        panel.Controls.Add(txtPassword);
        panel.Controls.Add(lblConfirmPassword);
        panel.Controls.Add(txtConfirmPassword);
        panel.Controls.Add(btnRegister);

        Controls.Add(panel);

        AcceptButton = btnRegister;
    }

    private void BtnRegisterClick(object sender, EventArgs e)
    {
        AuthResult result = _userService.Register(
            txtName.Text.Trim(),
            txtEmail.Text.Trim(),
            txtPassword.Text,
            txtConfirmPassword.Text);

        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show("Cadastro realizado com sucesso.", "Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Information);
        DialogResult = DialogResult.OK;
        Close();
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