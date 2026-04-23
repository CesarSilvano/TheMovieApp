using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAppSoftware.Forms;

partial class HomeForm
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
        this.pnlTop = new System.Windows.Forms.Panel();
        this.btnProfile = new System.Windows.Forms.Button();
        this.btnMyLists = new System.Windows.Forms.Button();
        this.lblAppTitle = new System.Windows.Forms.Label();
        this.pnlMain = new System.Windows.Forms.Panel();
        this.flowTrendingMovies = new System.Windows.Forms.FlowLayoutPanel();
        this.lblTrendingSection = new System.Windows.Forms.Label();
        this.flowPopularMovies = new System.Windows.Forms.FlowLayoutPanel();
        this.lblPopularSection = new System.Windows.Forms.Label();
        this.btnSearch = new System.Windows.Forms.Button();
        this.lblWelcome = new System.Windows.Forms.Label();
        this.pnlTop.SuspendLayout();
        this.pnlMain.SuspendLayout();
        this.SuspendLayout();

        // pnlTop
        this.pnlTop.BackColor = System.Drawing.Color.FromArgb(24, 24, 32);
        this.pnlTop.Controls.Add(this.btnProfile);
        this.pnlTop.Controls.Add(this.btnMyLists);
        this.pnlTop.Controls.Add(this.btnSearch);
        this.pnlTop.Controls.Add(this.lblAppTitle);
        this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlTop.Location = new System.Drawing.Point(0, 0);
        this.pnlTop.Name = "pnlTop";
        this.pnlTop.Size = new System.Drawing.Size(1280, 70);
        this.pnlTop.TabIndex = 0;

        // lblAppTitle
        this.lblAppTitle.AutoSize = true;
        this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblAppTitle.ForeColor = System.Drawing.Color.White;
        this.lblAppTitle.Location = new System.Drawing.Point(25, 18);
        this.lblAppTitle.Name = "lblAppTitle";
        this.lblAppTitle.Size = new System.Drawing.Size(120, 32);
        this.lblAppTitle.TabIndex = 0;
        this.lblAppTitle.Text = "MovieApp";

        // btnMyLists
        this.btnMyLists.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.btnMyLists.BackColor = System.Drawing.Color.FromArgb(50, 50, 62);
        this.btnMyLists.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnMyLists.ForeColor = System.Drawing.Color.White;
        this.btnMyLists.Location = new System.Drawing.Point(905, 18);
        this.btnMyLists.Name = "btnMyLists";
        this.btnMyLists.Size = new System.Drawing.Size(100, 34);
        this.btnMyLists.TabIndex = 1;
        this.btnMyLists.Text = "Listas";
        this.btnMyLists.UseVisualStyleBackColor = false;
        this.btnMyLists.Click += new System.EventHandler(this.BtnMyListsClick);

        // btnProfile
        this.btnProfile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.btnProfile.BackColor = System.Drawing.Color.FromArgb(50, 50, 62);
        this.btnProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnProfile.ForeColor = System.Drawing.Color.White;
        this.btnProfile.Location = new System.Drawing.Point(1135, 18);
        this.btnProfile.Name = "btnProfile";
        this.btnProfile.Size = new System.Drawing.Size(100, 34);
        this.btnProfile.TabIndex = 2;
        this.btnProfile.Text = "Perfil";
        this.btnProfile.UseVisualStyleBackColor = false;
        this.btnProfile.Click += new System.EventHandler(this.BtnProfileClick);

        // pnlMain
        this.pnlMain.AutoScroll = true;
        this.pnlMain.BackColor = System.Drawing.Color.FromArgb(18, 18, 24);
        this.pnlMain.Controls.Add(this.flowTrendingMovies);
        this.pnlMain.Controls.Add(this.lblTrendingSection);
        this.pnlMain.Controls.Add(this.flowPopularMovies);
        this.pnlMain.Controls.Add(this.lblPopularSection);
        this.pnlMain.Controls.Add(this.lblWelcome);
        this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlMain.Location = new System.Drawing.Point(0, 70);
        this.pnlMain.Name = "pnlMain";
        this.pnlMain.Padding = new System.Windows.Forms.Padding(25, 20, 25, 20);
        this.pnlMain.Size = new System.Drawing.Size(1280, 1140);
        this.pnlMain.TabIndex = 1;

        // lblWelcome
        this.lblWelcome.AutoSize = true;
        this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.lblWelcome.ForeColor = System.Drawing.Color.White;
        this.lblWelcome.Location = new System.Drawing.Point(28, 20);
        this.lblWelcome.Name = "lblWelcome";
        this.lblWelcome.Size = new System.Drawing.Size(243, 37);
        this.lblWelcome.TabIndex = 0;
        this.lblWelcome.Text = "Bem-vindo ao app";

        // btnSearch
        this.btnSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.btnSearch.BackColor = System.Drawing.Color.FromArgb(229, 9, 20);
        this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSearch.ForeColor = System.Drawing.Color.White;
        this.btnSearch.Location = new System.Drawing.Point(1020, 18);
        this.btnSearch.Name = "btnSearch";
        this.btnSearch.Size = new System.Drawing.Size(100, 34);
        this.btnSearch.TabIndex = 2;
        this.btnSearch.Text = "Buscar";
        this.btnSearch.UseVisualStyleBackColor = false;
        this.btnSearch.Click += new System.EventHandler(this.BtnSearch_Click);

        // lblPopularSection
        this.lblPopularSection.AutoSize = true;
        this.lblPopularSection.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.lblPopularSection.ForeColor = System.Drawing.Color.White;
        this.lblPopularSection.Location = new System.Drawing.Point(30, 90);
        this.lblPopularSection.Name = "lblPopularSection";
        this.lblPopularSection.Size = new System.Drawing.Size(111, 30);
        this.lblPopularSection.TabIndex = 3;
        this.lblPopularSection.Text = "Populares";

        // flowPopularMovies
        this.flowPopularMovies.AutoScroll = true;
        this.flowPopularMovies.Location = new System.Drawing.Point(31, 130);
        this.flowPopularMovies.Name = "flowPopularMovies";
        this.flowPopularMovies.Size = new System.Drawing.Size(1220, 440);
        this.flowPopularMovies.TabIndex = 4;
        this.flowPopularMovies.WrapContents = false;
        this.flowPopularMovies.AutoScroll = true;
        this.flowPopularMovies.Anchor = System.Windows.Forms.AnchorStyles.Top
            | System.Windows.Forms.AnchorStyles.Left
            | System.Windows.Forms.AnchorStyles.Right;

        // lblTrendingSection
        this.lblTrendingSection.AutoSize = true;
        this.lblTrendingSection.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.lblTrendingSection.ForeColor = System.Drawing.Color.White;
        this.lblTrendingSection.Location = new System.Drawing.Point(30, 575);
        this.lblTrendingSection.Name = "lblTrendingSection";
        this.lblTrendingSection.Size = new System.Drawing.Size(120, 30);
        this.lblTrendingSection.TabIndex = 5;
        this.lblTrendingSection.Text = "Tendências";

        // flowTrendingMovies
        this.flowTrendingMovies.AutoScroll = true;
        this.flowTrendingMovies.Location = new System.Drawing.Point(31, 615);
        this.flowTrendingMovies.Name = "flowTrendingMovies";
        this.flowTrendingMovies.Size = new System.Drawing.Size(1220, 440);
        this.flowTrendingMovies.TabIndex = 6;
        this.flowTrendingMovies.WrapContents = false;
        this.flowTrendingMovies.AutoScroll = true;
        this.flowTrendingMovies.Anchor = System.Windows.Forms.AnchorStyles.Top
            | System.Windows.Forms.AnchorStyles.Left
            | System.Windows.Forms.AnchorStyles.Right;

        // HomeForm
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1280, 1150);
        this.Controls.Add(this.pnlMain);
        this.Controls.Add(this.pnlTop);
        this.Name = "HomeForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "MovieApp - Home";
        this.pnlTop.ResumeLayout(false);
        this.pnlTop.PerformLayout();
        this.pnlMain.ResumeLayout(false);
        this.pnlMain.PerformLayout();
        this.ResumeLayout(false);

        this.Load += new System.EventHandler(this.HomeFormLoad);
    }

    private System.Windows.Forms.Panel pnlTop;
    private System.Windows.Forms.Button btnProfile;
    private System.Windows.Forms.Button btnMyLists;
    private System.Windows.Forms.Label lblAppTitle;
    private System.Windows.Forms.Panel pnlMain;
    private System.Windows.Forms.Label lblWelcome;
    private System.Windows.Forms.Button btnSearch;
    private System.Windows.Forms.Label lblPopularSection;
    private System.Windows.Forms.FlowLayoutPanel flowPopularMovies;
    private System.Windows.Forms.Label lblTrendingSection;
    private System.Windows.Forms.FlowLayoutPanel flowTrendingMovies;
}