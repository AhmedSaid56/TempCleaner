using System.Threading.Tasks;

namespace TempCleaner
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

        private async Task InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            btnCleanTemporaryFiles = new Button();
            progressBar1 = new ProgressBar();
            titleLabel = new Label();
            iconPictureBox = new PictureBox();
            mainContainerPanel = new Panel();
            lblVersion = new Label();
            lblCleaningFilePath = new Label();
            label1 = new Label();
            labelPercent = new Label();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox).BeginInit();
            mainContainerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // btnCleanTemporaryFiles
            // 
            btnCleanTemporaryFiles.Anchor = AnchorStyles.None;
            btnCleanTemporaryFiles.BackColor = Color.FromArgb(29, 185, 84);
            btnCleanTemporaryFiles.Cursor = Cursors.Hand;
            btnCleanTemporaryFiles.FlatAppearance.BorderSize = 0;
            btnCleanTemporaryFiles.FlatStyle = FlatStyle.Flat;
            btnCleanTemporaryFiles.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCleanTemporaryFiles.ForeColor = Color.White;
            btnCleanTemporaryFiles.Location = new Point(307, 225);
            btnCleanTemporaryFiles.Name = "btnCleanTemporaryFiles";
            btnCleanTemporaryFiles.Size = new Size(473, 86);
            btnCleanTemporaryFiles.TabIndex = 0;
            btnCleanTemporaryFiles.Text = "Clean Temporary Files";
            btnCleanTemporaryFiles.UseVisualStyleBackColor = false;
            btnCleanTemporaryFiles.Click += btnCleanTemporaryFiles_Click;
            // 
            // progressBar1
            // 
            progressBar1.Anchor = AnchorStyles.None;
            progressBar1.ForeColor = Color.FromArgb(29, 185, 84);
            progressBar1.Location = new Point(307, 344);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(473, 10);
            progressBar1.Style = ProgressBarStyle.Continuous;
            progressBar1.TabIndex = 1;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            titleLabel.ForeColor = Color.Black;
            titleLabel.Location = new Point(100, 40);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(192, 37);
            titleLabel.TabIndex = 3;
            titleLabel.Text = "Temp Cleaner";
            // 
            // iconPictureBox
            // 
            iconPictureBox.Image = Properties.Resources.CleanerImage;
            iconPictureBox.Location = new Point(40, 35);
            iconPictureBox.Name = "iconPictureBox";
            iconPictureBox.Size = new Size(48, 48);
            iconPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            iconPictureBox.TabIndex = 4;
            iconPictureBox.TabStop = false;
            // 
            // mainContainerPanel
            // 
            mainContainerPanel.BackColor = Color.White;
            mainContainerPanel.Controls.Add(lblVersion);
            mainContainerPanel.Controls.Add(lblCleaningFilePath);
            mainContainerPanel.Controls.Add(label1);
            mainContainerPanel.Controls.Add(titleLabel);
            mainContainerPanel.Controls.Add(iconPictureBox);
            mainContainerPanel.Controls.Add(btnCleanTemporaryFiles);
            mainContainerPanel.Controls.Add(progressBar1);
            mainContainerPanel.Controls.Add(labelPercent);
            mainContainerPanel.Dock = DockStyle.Fill;
            mainContainerPanel.Location = new Point(0, 0);
            mainContainerPanel.Name = "mainContainerPanel";
            mainContainerPanel.Padding = new Padding(40);
            mainContainerPanel.Size = new Size(1087, 536);
            mainContainerPanel.TabIndex = 2;
            // 
            // lblVersion
            // 
            lblVersion.AccessibleName = "lbl6";
            lblVersion.AutoSize = true;
            lblVersion.BackColor = Color.White;
            lblVersion.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVersion.ForeColor = Color.FromArgb(29, 185, 84);
            lblVersion.Location = new Point(438, 424);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(197, 41);
            lblVersion.TabIndex = 8;
            lblVersion.Text = "Version 1.1.0";
            // 
            // lblCleaningFilePath
            // 
            lblCleaningFilePath.AccessibleName = "";
            lblCleaningFilePath.AutoSize = true;
            lblCleaningFilePath.Font = new Font("Bodoni MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCleaningFilePath.ForeColor = Color.FromArgb(29, 185, 84);
            lblCleaningFilePath.Location = new Point(170, 141);
            lblCleaningFilePath.Name = "lblCleaningFilePath";
            lblCleaningFilePath.Size = new Size(0, 23);
            lblCleaningFilePath.TabIndex = 7;
            // 
            // label1
            // 
            label1.AccessibleName = "lbl6";
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(38, 134);
            label1.Name = "label1";
            label1.Size = new Size(126, 31);
            label1.TabIndex = 6;
            label1.Text = "Cleaning : ";
            // 
            // labelPercent
            // 
            labelPercent.Anchor = AnchorStyles.None;
            labelPercent.AutoSize = true;
            labelPercent.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelPercent.ForeColor = Color.Black;
            labelPercent.Location = new Point(798, 335);
            labelPercent.Name = "labelPercent";
            labelPercent.Size = new Size(41, 28);
            labelPercent.TabIndex = 5;
            labelPercent.Text = "0%";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1087, 536);
            Controls.Add(mainContainerPanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Temp Cleaner";
            ((System.ComponentModel.ISupportInitialize)iconPictureBox).EndInit();
            mainContainerPanel.ResumeLayout(false);
            mainContainerPanel.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCleanTemporaryFiles;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.PictureBox iconPictureBox;
        private System.Windows.Forms.Panel mainContainerPanel;
        private System.Windows.Forms.Label labelPercent;
        private Label label1;
        private Label lblCleaningFilePath;
        private Label lblVersion;
    }
}