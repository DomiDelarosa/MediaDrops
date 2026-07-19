namespace MediaDrops.Views
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblUrl = new System.Windows.Forms.Label();
            this.txtUrl = new System.Windows.Forms.TextBox();
            this.lblOutputPath = new System.Windows.Forms.Label();
            this.txtOutputPath = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnDownload = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();

            // dark theme
            var colorBackground = System.Drawing.Color.FromArgb(32, 32, 35);
            var colorPanel = System.Drawing.Color.FromArgb(24, 24, 27);
            var colorInputBack = System.Drawing.Color.FromArgb(45, 45, 48);
            var colorBorder = System.Drawing.Color.FromArgb(63, 63, 70);
            var colorText = System.Drawing.Color.FromArgb(220, 220, 220);
            var colorMuted = System.Drawing.Color.FromArgb(150, 150, 155);
            var colorAccent = System.Drawing.Color.FromArgb(0, 122, 204);
            var colorButtonBack = System.Drawing.Color.FromArgb(51, 51, 55);
            var fontBase = new System.Drawing.Font("Segoe UI", 9F);

            // pnlHeader
            this.pnlHeader.BackColor = colorPanel;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(520, 48);
            this.pnlHeader.TabIndex = 0;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblTitle.ForeColor = colorText;
            this.lblTitle.Location = new System.Drawing.Point(16, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(80, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "MediaDrops";

            // lblUrl
            this.lblUrl.AutoSize = true;
            this.lblUrl.Font = fontBase;
            this.lblUrl.ForeColor = colorMuted;
            this.lblUrl.Location = new System.Drawing.Point(16, 68);
            this.lblUrl.Name = "lblUrl";
            this.lblUrl.Size = new System.Drawing.Size(29, 15);
            this.lblUrl.TabIndex = 1;
            this.lblUrl.Text = "URL";

            // txtUrl
            this.txtUrl.BackColor = colorInputBack;
            this.txtUrl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUrl.Font = fontBase;
            this.txtUrl.ForeColor = colorText;
            this.txtUrl.Location = new System.Drawing.Point(16, 88);
            this.txtUrl.Name = "txtUrl";
            this.txtUrl.PlaceholderText = "https://...";
            this.txtUrl.Size = new System.Drawing.Size(488, 23);
            this.txtUrl.TabIndex = 2;

            // lblOutputPath
            this.lblOutputPath.AutoSize = true;
            this.lblOutputPath.Font = fontBase;
            this.lblOutputPath.ForeColor = colorMuted;
            this.lblOutputPath.Location = new System.Drawing.Point(16, 128);
            this.lblOutputPath.Name = "lblOutputPath";
            this.lblOutputPath.Size = new System.Drawing.Size(97, 15);
            this.lblOutputPath.TabIndex = 3;
            this.lblOutputPath.Text = "Carpeta destino";

            // txtOutputPath
            this.txtOutputPath.BackColor = colorInputBack;
            this.txtOutputPath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOutputPath.Font = fontBase;
            this.txtOutputPath.ForeColor = colorText;
            this.txtOutputPath.Location = new System.Drawing.Point(16, 148);
            this.txtOutputPath.Name = "txtOutputPath";
            this.txtOutputPath.ReadOnly = true;
            this.txtOutputPath.Size = new System.Drawing.Size(404, 23);
            this.txtOutputPath.TabIndex = 4;

            // btnBrowse
            this.btnBrowse.BackColor = colorButtonBack;
            this.btnBrowse.FlatAppearance.BorderColor = colorBorder;
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.Font = fontBase;
            this.btnBrowse.ForeColor = colorText;
            this.btnBrowse.Location = new System.Drawing.Point(426, 147);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(78, 25);
            this.btnBrowse.TabIndex = 5;
            this.btnBrowse.Text = "Examinar";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);

            // btnDownload
            this.btnDownload.BackColor = colorAccent;
            this.btnDownload.FlatAppearance.BorderSize = 0;
            this.btnDownload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDownload.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnDownload.ForeColor = System.Drawing.Color.White;
            this.btnDownload.Location = new System.Drawing.Point(16, 192);
            this.btnDownload.Name = "btnDownload";
            this.btnDownload.Size = new System.Drawing.Size(160, 34);
            this.btnDownload.TabIndex = 6;
            this.btnDownload.Text = "Descargar";
            this.btnDownload.UseVisualStyleBackColor = false;
            this.btnDownload.Click += new System.EventHandler(this.btnDownload_Click);

            // btnUpdate            
            this.btnUpdate.BackColor = colorButtonBack;
            this.btnUpdate.FlatAppearance.BorderColor = colorBorder;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = fontBase;
            this.btnUpdate.ForeColor = colorText;
            this.btnUpdate.Location = new System.Drawing.Point(184, 192);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(160, 34);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "Actualizar yt-dlp";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            // btnSettings
            this.btnSettings.BackColor = colorButtonBack;
            this.btnSettings.FlatAppearance.BorderColor = colorBorder;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = fontBase;
            this.btnSettings.ForeColor = colorText;
            this.btnSettings.Location = new System.Drawing.Point(352, 192);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(152, 34);
            this.btnSettings.TabIndex = 8;
            this.btnSettings.Text = "Guardar config.";
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = colorBackground;
            this.ClientSize = new System.Drawing.Size(520, 250);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDownload);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.txtOutputPath);
            this.Controls.Add(this.lblOutputPath);
            this.Controls.Add(this.txtUrl);
            this.Controls.Add(this.lblUrl);
            this.Controls.Add(this.pnlHeader);
            this.Font = fontBase;
            this.ForeColor = colorText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MediaDrops";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUrl;
        private System.Windows.Forms.TextBox txtUrl;
        private System.Windows.Forms.Label lblOutputPath;
        private System.Windows.Forms.TextBox txtOutputPath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnDownload;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnSettings;
    }
}
