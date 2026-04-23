using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAppSoftware.Controls;

partial class MovieCardControl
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
        this.pnlContainer = new System.Windows.Forms.Panel();
        this.btnAddToList = new System.Windows.Forms.Button();
        this.lblYear = new System.Windows.Forms.Label();
        this.lblRating = new System.Windows.Forms.Label();
        this.lblTitle = new System.Windows.Forms.Label();
        this.picPoster = new System.Windows.Forms.PictureBox();
        this.pnlContainer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picPoster)).BeginInit();
        this.SuspendLayout();

        // pnlContainer
        this.pnlContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(40)))));
        this.pnlContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pnlContainer.Controls.Add(this.btnAddToList);
        this.pnlContainer.Controls.Add(this.lblYear);
        this.pnlContainer.Controls.Add(this.lblRating);
        this.pnlContainer.Controls.Add(this.lblTitle);
        this.pnlContainer.Controls.Add(this.picPoster);
        this.pnlContainer.Location = new System.Drawing.Point(0, 0);
        this.pnlContainer.Name = "pnlContainer";
        this.pnlContainer.Size = new System.Drawing.Size(177, 339);
        this.pnlContainer.TabIndex = 0;
        this.pnlContainer.Click += new System.EventHandler(this.OnAnyPartClicked);

        // btnAddToList
        this.btnAddToList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(9)))), ((int)(((byte)(20)))));
        this.btnAddToList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAddToList.ForeColor = System.Drawing.Color.White;
        this.btnAddToList.Location = new System.Drawing.Point(9, 300);
        this.btnAddToList.Name = "btnAddToList";
        this.btnAddToList.Size = new System.Drawing.Size(157, 26);
        this.btnAddToList.TabIndex = 4;
        this.btnAddToList.Text = "+ Lista";
        this.btnAddToList.UseVisualStyleBackColor = false;
        this.btnAddToList.Click += new System.EventHandler(this.BtnAddToListClick);

        // lblYear
        this.lblYear.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblYear.ForeColor = System.Drawing.Color.Silver;
        this.lblYear.Location = new System.Drawing.Point(97, 275);
        this.lblYear.Name = "lblYear";
        this.lblYear.Size = new System.Drawing.Size(69, 19);
        this.lblYear.TabIndex = 3;
        this.lblYear.Text = "2025";
        this.lblYear.TextAlign = System.Drawing.ContentAlignment.TopRight;
        this.lblYear.Click += new System.EventHandler(this.OnAnyPartClicked);

        // lblRating
        this.lblRating.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblRating.ForeColor = System.Drawing.Color.Gold;
        this.lblRating.Location = new System.Drawing.Point(9, 275);
        this.lblRating.Name = "lblRating";
        this.lblRating.Size = new System.Drawing.Size(69, 19);
        this.lblRating.TabIndex = 2;
        this.lblRating.Text = "★ 8.5";
        this.lblRating.Click += new System.EventHandler(this.OnAnyPartClicked);

        // lblTitle
        this.lblTitle.AutoEllipsis = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.White;
        this.lblTitle.Location = new System.Drawing.Point(9, 236);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(157, 42);
        this.lblTitle.TabIndex = 1;
        this.lblTitle.Text = "Título do Filme";
        this.lblTitle.Click += new System.EventHandler(this.OnAnyPartClicked);

        // picPoster
        this.picPoster.BackColor = System.Drawing.Color.DimGray;
        this.picPoster.Location = new System.Drawing.Point(9, 9);
        this.picPoster.Name = "picPoster";
        this.picPoster.Size = new System.Drawing.Size(157, 221);
        this.picPoster.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picPoster.TabIndex = 0;
        this.picPoster.TabStop = false;
        this.picPoster.Click += new System.EventHandler(this.OnAnyPartClicked);

        // MovieCardControl
        this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.Controls.Add(this.pnlContainer);
        this.Name = "MovieCardControl";
        this.Size = new System.Drawing.Size(177, 339);
        this.pnlContainer.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picPoster)).EndInit();
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.Panel pnlContainer;
    private System.Windows.Forms.PictureBox picPoster;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblRating;
    private System.Windows.Forms.Label lblYear;
    private System.Windows.Forms.Button btnAddToList;
}