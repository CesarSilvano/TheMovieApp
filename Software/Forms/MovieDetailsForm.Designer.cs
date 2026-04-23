namespace MovieAppSoftware.Forms;

partial class MovieDetailsForm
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
        this.btnBack = new System.Windows.Forms.Button();
        this.lblHeader = new System.Windows.Forms.Label();
        this.pnlContent = new System.Windows.Forms.Panel();
        this.grpOverview = new System.Windows.Forms.GroupBox();
        this.rtbOverview = new System.Windows.Forms.RichTextBox();
        this.pnlInfo = new System.Windows.Forms.Panel();
        this.lblGenresValue = new System.Windows.Forms.Label();
        this.lblGenres = new System.Windows.Forms.Label();
        this.lblRuntimeValue = new System.Windows.Forms.Label();
        this.lblRuntime = new System.Windows.Forms.Label();
        this.lblReleaseDateValue = new System.Windows.Forms.Label();
        this.lblReleaseDate = new System.Windows.Forms.Label();
        this.lblRatingValue = new System.Windows.Forms.Label();
        this.lblRating = new System.Windows.Forms.Label();
        this.lblOriginalTitle = new System.Windows.Forms.Label();
        this.lblOriginalTitleCaption = new System.Windows.Forms.Label();
        this.lblTitle = new System.Windows.Forms.Label();
        this.picPoster = new System.Windows.Forms.PictureBox();
        this.picBackdrop = new System.Windows.Forms.PictureBox();
        this.btnAddToList = new System.Windows.Forms.Button();
        this.pnlTop.SuspendLayout();
        this.pnlContent.SuspendLayout();
        this.grpOverview.SuspendLayout();
        this.pnlInfo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picPoster)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.picBackdrop)).BeginInit();
        this.SuspendLayout();

        // pnlTop
        this.pnlTop.BackColor = System.Drawing.Color.FromArgb(24, 24, 32);
        this.pnlTop.Controls.Add(this.btnBack);
        this.pnlTop.Controls.Add(this.lblHeader);
        this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlTop.Location = new System.Drawing.Point(0, 0);
        this.pnlTop.Name = "pnlTop";
        this.pnlTop.Size = new System.Drawing.Size(1100, 70);
        this.pnlTop.TabIndex = 0;

        // btnBack
        this.btnBack.BackColor = System.Drawing.Color.FromArgb(50, 50, 62);
        this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnBack.ForeColor = System.Drawing.Color.White;
        this.btnBack.Location = new System.Drawing.Point(20, 18);
        this.btnBack.Name = "btnBack";
        this.btnBack.Size = new System.Drawing.Size(110, 34);
        this.btnBack.TabIndex = 0;
        this.btnBack.Text = "Voltar";
        this.btnBack.UseVisualStyleBackColor = false;
        this.btnBack.Click += new System.EventHandler(this.BtnBackClick);

        // lblHeader
        this.lblHeader.AutoSize = true;
        this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblHeader.ForeColor = System.Drawing.Color.White;
        this.lblHeader.Location = new System.Drawing.Point(160, 18);
        this.lblHeader.Name = "lblHeader";
        this.lblHeader.Size = new System.Drawing.Size(224, 32);
        this.lblHeader.TabIndex = 1;
        this.lblHeader.Text = "Detalhes do Filme";

        // pnlContent
        this.pnlContent.AutoScroll = true;
        this.pnlContent.BackColor = System.Drawing.Color.FromArgb(18, 18, 24);
        this.pnlContent.Controls.Add(this.grpOverview);
        this.pnlContent.Controls.Add(this.pnlInfo);
        this.pnlContent.Controls.Add(this.picBackdrop);
        this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlContent.Location = new System.Drawing.Point(0, 70);
        this.pnlContent.Name = "pnlContent";
        this.pnlContent.Padding = new System.Windows.Forms.Padding(20);
        this.pnlContent.Size = new System.Drawing.Size(1100, 680);
        this.pnlContent.TabIndex = 1;

        // picBackdrop
        this.picBackdrop.BackColor = System.Drawing.Color.DimGray;
        this.picBackdrop.Location = new System.Drawing.Point(20, 20);
        this.picBackdrop.Name = "picBackdrop";
        this.picBackdrop.Size = new System.Drawing.Size(1040, 220);
        this.picBackdrop.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        this.picBackdrop.TabIndex = 0;
        this.picBackdrop.TabStop = false;

        // pnlInfo
        this.pnlInfo.BackColor = System.Drawing.Color.FromArgb(24, 24, 32);
        this.pnlInfo.Controls.Add(this.lblGenresValue);
        this.pnlInfo.Controls.Add(this.lblGenres);
        this.pnlInfo.Controls.Add(this.lblRuntimeValue);
        this.pnlInfo.Controls.Add(this.lblRuntime);
        this.pnlInfo.Controls.Add(this.lblReleaseDateValue);
        this.pnlInfo.Controls.Add(this.lblReleaseDate);
        this.pnlInfo.Controls.Add(this.lblRatingValue);
        this.pnlInfo.Controls.Add(this.lblRating);
        this.pnlInfo.Controls.Add(this.lblOriginalTitle);
        this.pnlInfo.Controls.Add(this.lblOriginalTitleCaption);
        this.pnlInfo.Controls.Add(this.lblTitle);
        this.pnlInfo.Controls.Add(this.picPoster);
        this.pnlInfo.Location = new System.Drawing.Point(20, 260);
        this.pnlInfo.Name = "pnlInfo";
        this.pnlInfo.Size = new System.Drawing.Size(1040, 280);
        this.pnlInfo.TabIndex = 1;

        // picPoster
        this.picPoster.BackColor = System.Drawing.Color.Gray;
        this.picPoster.Location = new System.Drawing.Point(20, 20);
        this.picPoster.Name = "picPoster";
        this.picPoster.Size = new System.Drawing.Size(200, 240);
        this.picPoster.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        this.picPoster.TabIndex = 0;
        this.picPoster.TabStop = false;

        // lblTitle
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.White;
        this.lblTitle.Location = new System.Drawing.Point(245, 20);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(760, 45);
        this.lblTitle.TabIndex = 1;
        this.lblTitle.Text = "Título";

        // lblOriginalTitleCaption
        this.lblOriginalTitleCaption.AutoSize = true;
        this.lblOriginalTitleCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblOriginalTitleCaption.ForeColor = System.Drawing.Color.Gainsboro;
        this.lblOriginalTitleCaption.Location = new System.Drawing.Point(247, 75);
        this.lblOriginalTitleCaption.Name = "lblOriginalTitleCaption";
        this.lblOriginalTitleCaption.Size = new System.Drawing.Size(100, 19);
        this.lblOriginalTitleCaption.TabIndex = 2;
        this.lblOriginalTitleCaption.Text = "Título original:";

        // lblOriginalTitle
        this.lblOriginalTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblOriginalTitle.ForeColor = System.Drawing.Color.White;
        this.lblOriginalTitle.Location = new System.Drawing.Point(360, 75);
        this.lblOriginalTitle.Name = "lblOriginalTitle";
        this.lblOriginalTitle.Size = new System.Drawing.Size(645, 19);
        this.lblOriginalTitle.TabIndex = 3;
        this.lblOriginalTitle.Text = "-";

        // lblRating
        this.lblRating.AutoSize = true;
        this.lblRating.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblRating.ForeColor = System.Drawing.Color.Gold;
        this.lblRating.Location = new System.Drawing.Point(247, 120);
        this.lblRating.Name = "lblRating";
        this.lblRating.Size = new System.Drawing.Size(47, 20);
        this.lblRating.TabIndex = 4;
        this.lblRating.Text = "Nota:";

        // lblRatingValue
        this.lblRatingValue.AutoSize = true;
        this.lblRatingValue.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.lblRatingValue.ForeColor = System.Drawing.Color.White;
        this.lblRatingValue.Location = new System.Drawing.Point(360, 120);
        this.lblRatingValue.Name = "lblRatingValue";
        this.lblRatingValue.Size = new System.Drawing.Size(13, 20);
        this.lblRatingValue.TabIndex = 5;
        this.lblRatingValue.Text = "-";

        // lblReleaseDate
        this.lblReleaseDate.AutoSize = true;
        this.lblReleaseDate.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblReleaseDate.ForeColor = System.Drawing.Color.Gainsboro;
        this.lblReleaseDate.Location = new System.Drawing.Point(247, 155);
        this.lblReleaseDate.Name = "lblReleaseDate";
        this.lblReleaseDate.Size = new System.Drawing.Size(101, 20);
        this.lblReleaseDate.TabIndex = 6;
        this.lblReleaseDate.Text = "Lançamento:";

        // lblReleaseDateValue
        this.lblReleaseDateValue.AutoSize = true;
        this.lblReleaseDateValue.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.lblReleaseDateValue.ForeColor = System.Drawing.Color.White;
        this.lblReleaseDateValue.Location = new System.Drawing.Point(360, 155);
        this.lblReleaseDateValue.Name = "lblReleaseDateValue";
        this.lblReleaseDateValue.Size = new System.Drawing.Size(13, 20);
        this.lblReleaseDateValue.TabIndex = 7;
        this.lblReleaseDateValue.Text = "-";

        // lblRuntime
        this.lblRuntime.AutoSize = true;
        this.lblRuntime.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblRuntime.ForeColor = System.Drawing.Color.Gainsboro;
        this.lblRuntime.Location = new System.Drawing.Point(247, 190);
        this.lblRuntime.Name = "lblRuntime";
        this.lblRuntime.Size = new System.Drawing.Size(69, 20);
        this.lblRuntime.TabIndex = 8;
        this.lblRuntime.Text = "Duração:";

        // lblRuntimeValue
        this.lblRuntimeValue.AutoSize = true;
        this.lblRuntimeValue.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.lblRuntimeValue.ForeColor = System.Drawing.Color.White;
        this.lblRuntimeValue.Location = new System.Drawing.Point(360, 190);
        this.lblRuntimeValue.Name = "lblRuntimeValue";
        this.lblRuntimeValue.Size = new System.Drawing.Size(13, 20);
        this.lblRuntimeValue.TabIndex = 9;
        this.lblRuntimeValue.Text = "-";

        // lblGenres
        this.lblGenres.AutoSize = true;
        this.lblGenres.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblGenres.ForeColor = System.Drawing.Color.Gainsboro;
        this.lblGenres.Location = new System.Drawing.Point(247, 225);
        this.lblGenres.Name = "lblGenres";
        this.lblGenres.Size = new System.Drawing.Size(68, 20);
        this.lblGenres.TabIndex = 10;
        this.lblGenres.Text = "Gêneros:";

        // lblGenresValue
        this.lblGenresValue.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.lblGenresValue.ForeColor = System.Drawing.Color.White;
        this.lblGenresValue.Location = new System.Drawing.Point(360, 225);
        this.lblGenresValue.Name = "lblGenresValue";
        this.lblGenresValue.Size = new System.Drawing.Size(645, 40);
        this.lblGenresValue.TabIndex = 11;
        this.lblGenresValue.Text = "-";

        // grpOverview
        this.grpOverview.Controls.Add(this.rtbOverview);
        this.grpOverview.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.grpOverview.ForeColor = System.Drawing.Color.White;
        this.grpOverview.Location = new System.Drawing.Point(20, 560);
        this.grpOverview.Name = "grpOverview";
        this.grpOverview.Size = new System.Drawing.Size(1040, 220);
        this.grpOverview.TabIndex = 2;
        this.grpOverview.TabStop = false;
        this.grpOverview.Text = "Sinopse";

        // rtbOverview
        this.rtbOverview.BackColor = System.Drawing.Color.FromArgb(24, 24, 32);
        this.rtbOverview.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.rtbOverview.Dock = System.Windows.Forms.DockStyle.Fill;
        this.rtbOverview.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.rtbOverview.ForeColor = System.Drawing.Color.Gainsboro;
        this.rtbOverview.Location = new System.Drawing.Point(3, 25);
        this.rtbOverview.Name = "rtbOverview";
        this.rtbOverview.ReadOnly = true;
        this.rtbOverview.Size = new System.Drawing.Size(1034, 192);
        this.rtbOverview.TabIndex = 0;
        this.rtbOverview.Text = "";

        this.btnAddToList.BackColor = System.Drawing.Color.FromArgb(229, 9, 20);
        this.btnAddToList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAddToList.ForeColor = System.Drawing.Color.White;
        this.btnAddToList.Location = new System.Drawing.Point(825, 225);
        this.btnAddToList.Name = "btnAddToList";
        this.btnAddToList.Size = new System.Drawing.Size(180, 32);
        this.btnAddToList.TabIndex = 12;
        this.btnAddToList.Text = "Adicionar à lista";
        this.btnAddToList.UseVisualStyleBackColor = false;
        this.btnAddToList.Click += new System.EventHandler(this.BtnAddToListClick);

        // MovieDetailsForm
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(18, 18, 24);
        this.ClientSize = new System.Drawing.Size(1100, 750);
        this.Controls.Add(this.pnlContent);
        this.Controls.Add(this.pnlTop);
        this.Name = "MovieDetailsForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Detalhes do Filme";
        this.Load += new System.EventHandler(this.MovieDetailsFormLoad);
        this.pnlTop.ResumeLayout(false);
        this.pnlTop.PerformLayout();
        this.pnlContent.ResumeLayout(false);
        this.grpOverview.ResumeLayout(false);
        this.pnlInfo.ResumeLayout(false);
        this.pnlInfo.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picPoster)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.picBackdrop)).EndInit();
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.Panel pnlTop;
    private System.Windows.Forms.Button btnBack;
    private System.Windows.Forms.Label lblHeader;
    private System.Windows.Forms.Panel pnlContent;
    private System.Windows.Forms.PictureBox picBackdrop;
    private System.Windows.Forms.Panel pnlInfo;
    private System.Windows.Forms.PictureBox picPoster;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblOriginalTitleCaption;
    private System.Windows.Forms.Label lblOriginalTitle;
    private System.Windows.Forms.Label lblRating;
    private System.Windows.Forms.Label lblRatingValue;
    private System.Windows.Forms.Label lblReleaseDate;
    private System.Windows.Forms.Label lblReleaseDateValue;
    private System.Windows.Forms.Label lblRuntime;
    private System.Windows.Forms.Label lblRuntimeValue;
    private System.Windows.Forms.Label lblGenres;
    private System.Windows.Forms.Label lblGenresValue;
    private System.Windows.Forms.GroupBox grpOverview;
    private System.Windows.Forms.RichTextBox rtbOverview;
    private System.Windows.Forms.Button btnAddToList;
}