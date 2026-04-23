using System;
using System.Drawing;
using System.Windows.Forms;

namespace MovieAppSoftware.Forms;

public class CreateEditListForm : Form
{
    private TextBox txtName;
    private TextBox txtDescription;
    private CheckBox chkPublic;
    private Button btnSave;

    public string ListNameValue
    {
        get { return txtName.Text.Trim(); }
        set { txtName.Text = value; }
    }

    public string DescriptionValue
    {
        get { return txtDescription.Text.Trim(); }
        set { txtDescription.Text = value; }
    }

    public bool IsPublicValue
    {
        get { return chkPublic.Checked; }
        set { chkPublic.Checked = value; }
    }

    public CreateEditListForm(string title)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(460, 320);
        BackColor = Color.FromArgb(18, 18, 24);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        BuildLayout();
    }

    private void BuildLayout()
    {
        Panel panel = new()
        {
            Size = new Size(390, 260),
            Location = new Point(35, 25),
            BackColor = Color.FromArgb(24, 24, 32)
        };

        Label lblName = CreateLabel("Nome da lista", 20, 20);
        txtName = CreateTextBox(20, 45, 340);

        Label lblDescription = CreateLabel("Descrição", 20, 85);
        txtDescription = CreateTextBox(20, 110, 340);
        txtDescription.Multiline = true;
        txtDescription.Height = 70;

        chkPublic = new CheckBox
        {
            Text = "Lista pública",
            ForeColor = Color.White,
            Location = new Point(20, 195),
            AutoSize = true
        };

        btnSave = CreateButton("Salvar", 20, 220, 340, Color.FromArgb(229, 9, 20));
        btnSave.Click += BtnSaveClick;

        panel.Controls.Add(lblName);
        panel.Controls.Add(txtName);
        panel.Controls.Add(lblDescription);
        panel.Controls.Add(txtDescription);
        panel.Controls.Add(chkPublic);
        panel.Controls.Add(btnSave);

        Controls.Add(panel);

        AcceptButton = btnSave;
    }

    private void BtnSaveClick(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ListNameValue))
        {
            MessageBox.Show("Informe o nome da lista.", "Lista", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private Label CreateLabel(string text, int x, int y)
    {
        Label label = new()
        {
            Text = text,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Regular),
            AutoSize = true,
            Location = new Point(x, y)
        };

        return label;
    }

    private TextBox CreateTextBox(int x, int y, int width)
    {
        TextBox textBox = new()
        {
            Location = new Point(x, y),
            Size = new Size(width, 25),
            BackColor = Color.FromArgb(40, 40, 52),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        return textBox;
    }

    private Button CreateButton(string text, int x, int y, int width, Color backColor)
    {
        Button button = new()
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, 32),
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        return button;
    }
}