using MovieAppAPI.Domain.Users;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MovieAppSoftware.Forms;

public class ProfileForm : Form
{
    private readonly IUserService _userService;

    private TextBox txtName;
    private TextBox txtEmail;
    private TextBox txtPassword;
    private TextBox txtConfirmPassword;
    private Label lblCreatedAtValue;
    private Button btnSave;
    private Button btnLogout;

    public ProfileForm(IUserService userService)
    {
        _userService = userService;
        BuildLayout();
        Shown += ProfileForm_Shown;
    }

    private void BuildLayout()
    {
        Text = "Perfil";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(520, 430);
        BackColor = Color.FromArgb(18, 18, 24);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Panel panel = new()
        {
            Size = new Size(440, 355),
            Location = new Point(40, 30),
            BackColor = Color.FromArgb(24, 24, 32)
        };

        Label lblTitle = new Label
        {
            Text = "Meu perfil",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 15)
        };

        Label lblName = CreateLabel("Nome", 20, 65);
        txtName = CreateTextBox(20, 90, 390);

        Label lblEmail = CreateLabel("E-mail", 20, 125);
        txtEmail = CreateTextBox(20, 150, 390);

        Label lblPassword = CreateLabel("Nova senha (opcional)", 20, 185);
        txtPassword = CreateTextBox(20, 210, 390);
        txtPassword.UseSystemPasswordChar = true;

        Label lblConfirmPassword = CreateLabel("Confirmar nova senha", 20, 245);
        txtConfirmPassword = CreateTextBox(20, 270, 390);
        txtConfirmPassword.UseSystemPasswordChar = true;

        Label lblCreatedAt = CreateLabel("Conta criada em:", 20, 305);
        lblCreatedAtValue = CreateLabel("-", 140, 305);

        btnSave = CreateButton("Salvar", 20, 330, 180, Color.FromArgb(229, 9, 20));
        btnSave.Click += BtnSaveClick;

        btnLogout = CreateButton("Sair da conta", 230, 330, 180, Color.FromArgb(50, 50, 62));
        btnLogout.Click += BtnLogoutClick;

        panel.Controls.Add(lblTitle);
        panel.Controls.Add(lblName);
        panel.Controls.Add(txtName);
        panel.Controls.Add(lblEmail);
        panel.Controls.Add(txtEmail);
        panel.Controls.Add(lblPassword);
        panel.Controls.Add(txtPassword);
        panel.Controls.Add(lblConfirmPassword);
        panel.Controls.Add(txtConfirmPassword);
        panel.Controls.Add(lblCreatedAt);
        panel.Controls.Add(lblCreatedAtValue);
        panel.Controls.Add(btnSave);
        panel.Controls.Add(btnLogout);

        Controls.Add(panel);
    }

    private void ProfileForm_Shown(object sender, EventArgs e) =>
        LoadUser();

    private void LoadUser()
    {
        AppUser user = _userService.GetCurrentUser();

        if (user == null)
        {
            MessageBox.Show("Nenhum usuário autenticado.", "Perfil", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Close();
            return;
        }

        txtName.Text = user.Name;
        txtEmail.Text = user.Email;
        txtPassword.Text = string.Empty;
        txtConfirmPassword.Text = string.Empty;
        lblCreatedAtValue.Text = user.CreatedAt.ToString("dd/MM/yyyy HH:mm");
    }

    private void BtnSaveClick(object sender, EventArgs e)
    {
        AppUser user = _userService.GetCurrentUser();

        if (user == null)
        {
            MessageBox.Show("Nenhum usuário autenticado.", "Perfil", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        OperationResult result = _userService.UpdateProfile(
            user.Id,
            txtName.Text.Trim(),
            txtEmail.Text.Trim(),
            txtPassword.Text,
            txtConfirmPassword.Text);

        if (!result.Success)
        {
            MessageBox.Show(result.Message, "Perfil", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show("Perfil atualizado com sucesso.", "Perfil", MessageBoxButtons.OK, MessageBoxIcon.Information);
        LoadUser();
    }

    private void BtnLogoutClick(object sender, EventArgs e)
    {
        DialogResult confirm = MessageBox.Show(
            "Deseja sair da conta atual?",
            "Sair",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
            return;

        _userService.Logout();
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