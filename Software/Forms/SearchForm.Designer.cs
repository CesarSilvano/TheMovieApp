using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAppSoftware.Forms;

partial class SearchForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.chkUseYear = new System.Windows.Forms.CheckBox();
        this.pnlTop = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.pnlFilters = new System.Windows.Forms.Panel();
        this.btnClearFilters = new System.Windows.Forms.Button();
        this.btnSearch = new System.Windows.Forms.Button();
        this.cmbSortBy = new System.Windows.Forms.ComboBox();
        this.lblSortBy = new System.Windows.Forms.Label();
        this.nudYear = new System.Windows.Forms.NumericUpDown();
        this.lblYear = new System.Windows.Forms.Label();
        this.cmbGenre = new System.Windows.Forms.ComboBox();
        this.lblGenre = new System.Windows.Forms.Label();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.lblSearch = new System.Windows.Forms.Label();
        this.lblResultInfo = new System.Windows.Forms.Label();
        this.flowResults = new System.Windows.Forms.FlowLayoutPanel();
        this.btnProfile = new System.Windows.Forms.Button();
        this.btnMyLists = new System.Windows.Forms.Button();
        this.btnClose = new System.Windows.Forms.Button();
        this.lblEmptyResults = new System.Windows.Forms.Label();
        this.pnlTop.SuspendLayout();
        this.pnlFilters.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudYear)).BeginInit();
        this.SuspendLayout();

        // pnlTop
        this.pnlTop.BackColor = System.Drawing.Color.FromArgb(24, 24, 32);
        this.pnlTop.Controls.Add(this.lblTitle);
        this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlTop.Location = new System.Drawing.Point(0, 0);
        this.pnlTop.Name = "pnlTop";
        this.pnlTop.Size = new System.Drawing.Size(1280, 70);
        this.pnlTop.TabIndex = 0;
        this.pnlTop.Controls.Add(this.btnMyLists);
        this.pnlTop.Controls.Add(this.btnProfile);
        this.pnlTop.Controls.Add(this.btnClose);

        // lblTitle
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.White;
        this.lblTitle.Location = new System.Drawing.Point(24, 18);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(211, 32);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Busca de Filmes";

        // pnlFilters
        this.pnlFilters.BackColor = System.Drawing.Color.FromArgb(24, 24, 32);
        this.pnlFilters.Controls.Add(this.btnClearFilters);
        this.pnlFilters.Controls.Add(this.btnSearch);
        this.pnlFilters.Controls.Add(this.cmbSortBy);
        this.pnlFilters.Controls.Add(this.lblSortBy);
        this.pnlFilters.Controls.Add(this.chkUseYear);
        this.pnlFilters.Controls.Add(this.nudYear);
        this.pnlFilters.Controls.Add(this.lblYear);
        this.pnlFilters.Controls.Add(this.cmbGenre);
        this.pnlFilters.Controls.Add(this.lblGenre);
        this.pnlFilters.Controls.Add(this.txtSearch);
        this.pnlFilters.Controls.Add(this.lblSearch);
        this.pnlFilters.Location = new System.Drawing.Point(24, 90);
        this.pnlFilters.Name = "pnlFilters";
        this.pnlFilters.Size = new System.Drawing.Size(1230, 150);
        this.pnlFilters.TabIndex = 1;

        // lblSearch
        this.lblSearch.AutoSize = true;
        this.lblSearch.ForeColor = System.Drawing.Color.White;
        this.lblSearch.Location = new System.Drawing.Point(20, 20);
        this.lblSearch.Name = "lblSearch";
        this.lblSearch.Size = new System.Drawing.Size(103, 15);
        this.lblSearch.TabIndex = 0;
        this.lblSearch.Text = "Nome do filme";

        // txtSearch
        this.txtSearch.BackColor = System.Drawing.Color.FromArgb(40, 40, 52);
        this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtSearch.ForeColor = System.Drawing.Color.White;
        this.txtSearch.Location = new System.Drawing.Point(20, 42);
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.Size = new System.Drawing.Size(350, 23);
        this.txtSearch.TabIndex = 1;
        this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtSearchKeyDown);

        // lblGenre
        this.lblGenre.AutoSize = true;
        this.lblGenre.ForeColor = System.Drawing.Color.White;
        this.lblGenre.Location = new System.Drawing.Point(390, 20);
        this.lblGenre.Name = "lblGenre";
        this.lblGenre.Size = new System.Drawing.Size(45, 15);
        this.lblGenre.TabIndex = 2;
        this.lblGenre.Text = "Gênero";

        // cmbGenre
        this.cmbGenre.BackColor = System.Drawing.Color.FromArgb(40, 40, 52);
        this.cmbGenre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbGenre.ForeColor = System.Drawing.Color.White;
        this.cmbGenre.FormattingEnabled = true;
        this.cmbGenre.Location = new System.Drawing.Point(390, 42);
        this.cmbGenre.Name = "cmbGenre";
        this.cmbGenre.Size = new System.Drawing.Size(220, 23);
        this.cmbGenre.TabIndex = 3;

        // lblYear
        this.lblYear.AutoSize = true;
        this.lblYear.ForeColor = System.Drawing.Color.White;
        this.lblYear.Location = new System.Drawing.Point(630, 20);
        this.lblYear.Name = "lblYear";
        this.lblYear.Size = new System.Drawing.Size(29, 15);
        this.lblYear.TabIndex = 4;
        this.lblYear.Text = "Ano";

        // chkUseYear
        this.chkUseYear.AutoSize = true;
        this.chkUseYear.ForeColor = System.Drawing.Color.White;
        this.chkUseYear.Location = new System.Drawing.Point(630, 72);
        this.chkUseYear.Name = "chkUseYear";
        this.chkUseYear.Size = new System.Drawing.Size(103, 19);
        this.chkUseYear.TabIndex = 6;
        this.chkUseYear.Text = "Filtrar por ano";
        this.chkUseYear.UseVisualStyleBackColor = true;

        // nudYear
        this.nudYear.BackColor = System.Drawing.Color.FromArgb(40, 40, 52);
        this.nudYear.ForeColor = System.Drawing.Color.White;
        this.nudYear.Location = new System.Drawing.Point(630, 42);
        this.nudYear.Name = "nudYear";
        this.nudYear.Size = new System.Drawing.Size(120, 23);
        this.nudYear.TabIndex = 5;

        // lblSortBy
        this.lblSortBy.AutoSize = true;
        this.lblSortBy.ForeColor = System.Drawing.Color.White;
        this.lblSortBy.Location = new System.Drawing.Point(770, 20);
        this.lblSortBy.Name = "lblSortBy";
        this.lblSortBy.Size = new System.Drawing.Size(74, 15);
        this.lblSortBy.TabIndex = 6;
        this.lblSortBy.Text = "Ordenação";

        // cmbSortBy
        this.cmbSortBy.BackColor = System.Drawing.Color.FromArgb(40, 40, 52);
        this.cmbSortBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbSortBy.ForeColor = System.Drawing.Color.White;
        this.cmbSortBy.FormattingEnabled = true;
        this.cmbSortBy.Location = new System.Drawing.Point(770, 42);
        this.cmbSortBy.Name = "cmbSortBy";
        this.cmbSortBy.Size = new System.Drawing.Size(260, 23);
        this.cmbSortBy.TabIndex = 7;

        // btnSearch
        this.btnSearch.BackColor = System.Drawing.Color.FromArgb(229, 9, 20);
        this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSearch.ForeColor = System.Drawing.Color.White;
        this.btnSearch.Location = new System.Drawing.Point(1048, 38);
        this.btnSearch.Name = "btnSearch";
        this.btnSearch.Size = new System.Drawing.Size(80, 30);
        this.btnSearch.TabIndex = 8;
        this.btnSearch.Text = "Buscar";
        this.btnSearch.UseVisualStyleBackColor = false;
        this.btnSearch.Click += new System.EventHandler(this.BtnSearchClick);

        // btnClearFilters
        this.btnClearFilters.BackColor = System.Drawing.Color.FromArgb(50, 50, 62);
        this.btnClearFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnClearFilters.ForeColor = System.Drawing.Color.White;
        this.btnClearFilters.Location = new System.Drawing.Point(1140, 38);
        this.btnClearFilters.Name = "btnClearFilters";
        this.btnClearFilters.Size = new System.Drawing.Size(70, 30);
        this.btnClearFilters.TabIndex = 9;
        this.btnClearFilters.Text = "Limpar";
        this.btnClearFilters.UseVisualStyleBackColor = false;
        this.btnClearFilters.Click += new System.EventHandler(this.BtnClearFiltersClick);

        // lblResultInfo
        this.lblResultInfo.AutoSize = true;
        this.lblResultInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblResultInfo.ForeColor = System.Drawing.Color.White;
        this.lblResultInfo.Location = new System.Drawing.Point(28, 258);
        this.lblResultInfo.Name = "lblResultInfo";
        this.lblResultInfo.Size = new System.Drawing.Size(173, 19);
        this.lblResultInfo.TabIndex = 2;
        this.lblResultInfo.Text = "Nenhuma busca realizada";

        // lblEmptyResults
        this.lblEmptyResults.AutoSize = true;
        this.lblEmptyResults.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic);
        this.lblEmptyResults.ForeColor = System.Drawing.Color.Gainsboro;
        this.lblEmptyResults.Location = new System.Drawing.Point(28, 290);
        this.lblEmptyResults.Name = "lblEmptyResults";
        this.lblEmptyResults.Size = new System.Drawing.Size(170, 20);
        this.lblEmptyResults.TabIndex = 4;
        this.lblEmptyResults.Text = "Nenhum filme encontrado";
        this.lblEmptyResults.Visible = false;

        // flowResults
        this.flowResults.AutoScroll = true;
        this.flowResults.Location = new System.Drawing.Point(24, 290);
        this.flowResults.Name = "flowResults";
        this.flowResults.Size = new System.Drawing.Size(1230, 430);
        this.flowResults.TabIndex = 3;

        // btnMyLists
        this.btnMyLists.BackColor = System.Drawing.Color.FromArgb(50, 50, 62);
        this.btnMyLists.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnMyLists.ForeColor = System.Drawing.Color.White;
        this.btnMyLists.Location = new System.Drawing.Point(930, 18);
        this.btnMyLists.Name = "btnMyLists";
        this.btnMyLists.Size = new System.Drawing.Size(100, 32);
        this.btnMyLists.TabIndex = 1;
        this.btnMyLists.Text = "Listas";
        this.btnMyLists.UseVisualStyleBackColor = false;
        this.btnMyLists.Click += new System.EventHandler(this.BtnMyListsClick);

        // btnProfile
        this.btnProfile.BackColor = System.Drawing.Color.FromArgb(50, 50, 62);
        this.btnProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnProfile.ForeColor = System.Drawing.Color.White;
        this.btnProfile.Location = new System.Drawing.Point(1040, 18);
        this.btnProfile.Name = "btnProfile";
        this.btnProfile.Size = new System.Drawing.Size(90, 32);
        this.btnProfile.TabIndex = 2;
        this.btnProfile.Text = "Perfil";
        this.btnProfile.UseVisualStyleBackColor = false;
        this.btnProfile.Click += new System.EventHandler(this.BtnProfileClick);

        // btnClose
        this.btnClose.BackColor = System.Drawing.Color.FromArgb(229, 9, 20);
        this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnClose.ForeColor = System.Drawing.Color.White;
        this.btnClose.Location = new System.Drawing.Point(1140, 18);
        this.btnClose.Name = "btnClose";
        this.btnClose.Size = new System.Drawing.Size(90, 32);
        this.btnClose.TabIndex = 3;
        this.btnClose.Text = "Fechar";
        this.btnClose.UseVisualStyleBackColor = false;
        this.btnClose.Click += new System.EventHandler(this.BtnCloseClick);

        // SearchForm
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(18, 18, 24);
        this.ClientSize = new System.Drawing.Size(1280, 750);
        this.Controls.Add(this.flowResults);
        this.Controls.Add(this.lblResultInfo);
        this.Controls.Add(this.pnlFilters);
        this.Controls.Add(this.pnlTop);
        this.Controls.Add(this.lblEmptyResults);
        this.Name = "SearchForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Busca de Filmes";
        this.Load += new System.EventHandler(this.SearchFormLoad);
        this.pnlTop.ResumeLayout(false);
        this.pnlTop.PerformLayout();
        this.pnlFilters.ResumeLayout(false);
        this.pnlFilters.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudYear)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Panel pnlTop;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Panel pnlFilters;
    private System.Windows.Forms.Label lblSearch;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Label lblGenre;
    private System.Windows.Forms.ComboBox cmbGenre;
    private System.Windows.Forms.Label lblYear;
    private System.Windows.Forms.NumericUpDown nudYear;
    private System.Windows.Forms.Label lblSortBy;
    private System.Windows.Forms.ComboBox cmbSortBy;
    private System.Windows.Forms.Button btnSearch;
    private System.Windows.Forms.Button btnClearFilters;
    private System.Windows.Forms.Label lblResultInfo;
    private System.Windows.Forms.FlowLayoutPanel flowResults;
    private System.Windows.Forms.CheckBox chkUseYear;
    private System.Windows.Forms.Button btnProfile;
    private System.Windows.Forms.Button btnMyLists;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Label lblEmptyResults;
}