namespace VirusAntivirusSimulation
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageVirus = new System.Windows.Forms.TabPage();
            this.btnDeleteFile = new System.Windows.Forms.Button();
            this.btnCreateFiles = new System.Windows.Forms.Button();
            this.btnEncryptFiles = new System.Windows.Forms.Button();
            this.btnSlowComputer = new System.Windows.Forms.Button();
            this.lblVirusStatus = new System.Windows.Forms.Label();
            this.tabPageAntivirus = new System.Windows.Forms.TabPage();
            this.btnQuarantineFile = new System.Windows.Forms.Button();
            this.btnRemoveVirus = new System.Windows.Forms.Button();
            this.btnScanSystem = new System.Windows.Forms.Button();
            this.lstScanResults = new System.Windows.Forms.ListBox();
            this.lblAntivirusStatus = new System.Windows.Forms.Label();
            this.tabPageLogs = new System.Windows.Forms.TabPage();
            this.txtLogs = new System.Windows.Forms.TextBox();
            this.btnClearLogs = new System.Windows.Forms.Button();
            this.btnSaveLogs = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.progressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.btnSystemInfo = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPageVirus.SuspendLayout();
            this.tabPageAntivirus.SuspendLayout();
            this.tabPageLogs.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageVirus);
            this.tabControl1.Controls.Add(this.tabPageAntivirus);
            this.tabControl1.Controls.Add(this.tabPageLogs);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(584, 461);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageVirus
            // 
            this.tabPageVirus.Controls.Add(this.btnSystemInfo);
            this.tabPageVirus.Controls.Add(this.btnDeleteFile);
            this.tabPageVirus.Controls.Add(this.btnCreateFiles);
            this.tabPageVirus.Controls.Add(this.btnEncryptFiles);
            this.tabPageVirus.Controls.Add(this.btnSlowComputer);
            this.tabPageVirus.Controls.Add(this.lblVirusStatus);
            this.tabPageVirus.Location = new System.Drawing.Point(4, 22);
            this.tabPageVirus.Name = "tabPageVirus";
            this.tabPageVirus.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageVirus.Size = new System.Drawing.Size(576, 435);
            this.tabPageVirus.TabIndex = 0;
            this.tabPageVirus.Text = "Virüs Simülasyonu";
            this.tabPageVirus.UseVisualStyleBackColor = true;
            // 
            // btnDeleteFile
            // 
            this.btnDeleteFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnDeleteFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDeleteFile.Location = new System.Drawing.Point(23, 202);
            this.btnDeleteFile.Name = "btnDeleteFile";
            this.btnDeleteFile.Size = new System.Drawing.Size(200, 40);
            this.btnDeleteFile.TabIndex = 4;
            this.btnDeleteFile.Text = "Test Dosyası Sil";
            this.btnDeleteFile.UseVisualStyleBackColor = false;
            this.btnDeleteFile.Click += new System.EventHandler(this.btnDeleteFile_Click);
            // 
            // btnCreateFiles
            // 
            this.btnCreateFiles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnCreateFiles.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCreateFiles.Location = new System.Drawing.Point(23, 28);
            this.btnCreateFiles.Name = "btnCreateFiles";
            this.btnCreateFiles.Size = new System.Drawing.Size(200, 40);
            this.btnCreateFiles.TabIndex = 3;
            this.btnCreateFiles.Text = "Çok Sayıda Dosya Oluştur";
            this.btnCreateFiles.UseVisualStyleBackColor = false;
            this.btnCreateFiles.Click += new System.EventHandler(this.btnCreateFiles_Click);
            // 
            // btnEncryptFiles
            // 
            this.btnEncryptFiles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnEncryptFiles.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnEncryptFiles.Location = new System.Drawing.Point(23, 148);
            this.btnEncryptFiles.Name = "btnEncryptFiles";
            this.btnEncryptFiles.Size = new System.Drawing.Size(200, 40);
            this.btnEncryptFiles.TabIndex = 2;
            this.btnEncryptFiles.Text = "Dosyaları Şifrele (Simülasyon)";
            this.btnEncryptFiles.UseVisualStyleBackColor = false;
            this.btnEncryptFiles.Click += new System.EventHandler(this.btnEncryptFiles_Click);
            // 
            // btnSlowComputer
            // 
            this.btnSlowComputer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSlowComputer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSlowComputer.Location = new System.Drawing.Point(23, 88);
            this.btnSlowComputer.Name = "btnSlowComputer";
            this.btnSlowComputer.Size = new System.Drawing.Size(200, 40);
            this.btnSlowComputer.TabIndex = 1;
            this.btnSlowComputer.Text = "Sistemi Yavaşlat (Simülasyon)";
            this.btnSlowComputer.UseVisualStyleBackColor = false;
            this.btnSlowComputer.Click += new System.EventHandler(this.btnSlowComputer_Click);
            // 
            // lblVirusStatus
            // 
            this.lblVirusStatus.AutoSize = true;
            this.lblVirusStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblVirusStatus.Location = new System.Drawing.Point(20, 280);
            this.lblVirusStatus.Name = "lblVirusStatus";
            this.lblVirusStatus.Size = new System.Drawing.Size(98, 16);
            this.lblVirusStatus.TabIndex = 0;
            this.lblVirusStatus.Text = "Durum: Bekliyor";
            // 
            // tabPageAntivirus
            // 
            this.tabPageAntivirus.Controls.Add(this.btnQuarantineFile);
            this.tabPageAntivirus.Controls.Add(this.btnRemoveVirus);
            this.tabPageAntivirus.Controls.Add(this.btnScanSystem);
            this.tabPageAntivirus.Controls.Add(this.lstScanResults);
            this.tabPageAntivirus.Controls.Add(this.lblAntivirusStatus);
            this.tabPageAntivirus.Location = new System.Drawing.Point(4, 22);
            this.tabPageAntivirus.Name = "tabPageAntivirus";
            this.tabPageAntivirus.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageAntivirus.Size = new System.Drawing.Size(576, 435);
            this.tabPageAntivirus.TabIndex = 1;
            this.tabPageAntivirus.Text = "Antivirüs";
            this.tabPageAntivirus.UseVisualStyleBackColor = true;
            // 
            // btnQuarantineFile
            // 
            this.btnQuarantineFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btnQuarantineFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnQuarantineFile.Location = new System.Drawing.Point(363, 88);
            this.btnQuarantineFile.Name = "btnQuarantineFile";
            this.btnQuarantineFile.Size = new System.Drawing.Size(180, 40);
            this.btnQuarantineFile.TabIndex = 4;
            this.btnQuarantineFile.Text = "Dosyayı Karantinaya Al";
            this.btnQuarantineFile.UseVisualStyleBackColor = false;
            this.btnQuarantineFile.Click += new System.EventHandler(this.btnQuarantineFile_Click);
            // 
            // btnRemoveVirus
            // 
            this.btnRemoveVirus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnRemoveVirus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnRemoveVirus.Location = new System.Drawing.Point(363, 38);
            this.btnRemoveVirus.Name = "btnRemoveVirus";
            this.btnRemoveVirus.Size = new System.Drawing.Size(180, 40);
            this.btnRemoveVirus.TabIndex = 3;
            this.btnRemoveVirus.Text = "Virüsü Temizle";
            this.btnRemoveVirus.UseVisualStyleBackColor = false;
            this.btnRemoveVirus.Click += new System.EventHandler(this.btnRemoveVirus_Click);
            // 
            // btnScanSystem
            // 
            this.btnScanSystem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnScanSystem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnScanSystem.Location = new System.Drawing.Point(363, 148);
            this.btnScanSystem.Name = "btnScanSystem";
            this.btnScanSystem.Size = new System.Drawing.Size(180, 40);
            this.btnScanSystem.TabIndex = 2;
            this.btnScanSystem.Text = "Sistemi Tara";
            this.btnScanSystem.UseVisualStyleBackColor = false;
            this.btnScanSystem.Click += new System.EventHandler(this.btnScanSystem_Click);
            // 
            // lstScanResults
            // 
            this.lstScanResults.FormattingEnabled = true;
            this.lstScanResults.ItemHeight = 16;
            this.lstScanResults.Location = new System.Drawing.Point(23, 38);
            this.lstScanResults.Name = "lstScanResults";
            this.lstScanResults.Size = new System.Drawing.Size(320, 180);
            this.lstScanResults.TabIndex = 1;
            // 
            // lblAntivirusStatus
            // 
            this.lblAntivirusStatus.AutoSize = true;
            this.lblAntivirusStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAntivirusStatus.Location = new System.Drawing.Point(20, 280);
            this.lblAntivirusStatus.Name = "lblAntivirusStatus";
            this.lblAntivirusStatus.Size = new System.Drawing.Size(159, 16);
            this.lblAntivirusStatus.TabIndex = 0;
            this.lblAntivirusStatus.Text = "Son tarama: Henüz yapılmadı";
            // 
            // tabPageLogs
            // 
            this.tabPageLogs.Controls.Add(this.txtLogs);
            this.tabPageLogs.Controls.Add(this.btnClearLogs);
            this.tabPageLogs.Controls.Add(this.btnSaveLogs);
            this.tabPageLogs.Location = new System.Drawing.Point(4, 22);
            this.tabPageLogs.Name = "tabPageLogs";
            this.tabPageLogs.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageLogs.Size = new System.Drawing.Size(576, 435);
            this.tabPageLogs.TabIndex = 2;
            this.tabPageLogs.Text = "Log Kayıtları";
            this.tabPageLogs.UseVisualStyleBackColor = true;
            // 
            // txtLogs
            // 
            this.txtLogs.Location = new System.Drawing.Point(23, 38);
            this.txtLogs.Multiline = true;
            this.txtLogs.Name = "txtLogs";
            this.txtLogs.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLogs.Size = new System.Drawing.Size(520, 320);
            this.txtLogs.TabIndex = 2;
            // 
            // btnClearLogs
            // 
            this.btnClearLogs.Location = new System.Drawing.Point(163, 380);
            this.btnClearLogs.Name = "btnClearLogs";
            this.btnClearLogs.Size = new System.Drawing.Size(120, 40);
            this.btnClearLogs.TabIndex = 1;
            this.btnClearLogs.Text = "Logları Temizle";
            this.btnClearLogs.UseVisualStyleBackColor = true;
            this.btnClearLogs.Click += new System.EventHandler(this.btnClearLogs_Click);
            // 
            // btnSaveLogs
            // 
            this.btnSaveLogs.Location = new System.Drawing.Point(23, 380);
            this.btnSaveLogs.Name = "btnSaveLogs";
            this.btnSaveLogs.Size = new System.Drawing.Size(120, 40);
            this.btnSaveLogs.TabIndex = 0;
            this.btnSaveLogs.Text = "Logları Kaydet";
            this.btnSaveLogs.UseVisualStyleBackColor = true;
            this.btnSaveLogs.Click += new System.EventHandler(this.btnSaveLogs_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.progressBar});
            this.statusStrip1.Location = new System.Drawing.Point(0, 461);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(584, 22);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(81, 17);
            this.lblStatus.Text = "Hazır durumda";
            // 
            // progressBar
            // 
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(100, 16);
            // 
            // btnSystemInfo
            // 
            this.btnSystemInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSystemInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSystemInfo.Location = new System.Drawing.Point(23, 256);
            this.btnSystemInfo.Name = "btnSystemInfo";
            this.btnSystemInfo.Size = new System.Drawing.Size(200, 40);
            this.btnSystemInfo.TabIndex = 5;
            this.btnSystemInfo.Text = "Sistem Bilgisi Göster";
            this.btnSystemInfo.UseVisualStyleBackColor = false;
            this.btnSystemInfo.Click += new System.EventHandler(this.btnSystemInfo_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 483);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.statusStrip1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Virüs ve Antivirüs Simülasyonu - Eğitim Amaçlı";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPageVirus.ResumeLayout(false);
            this.tabPageVirus.PerformLayout();
            this.tabPageAntivirus.ResumeLayout(false);
            this.tabPageAntivirus.PerformLayout();
            this.tabPageLogs.ResumeLayout(false);
            this.tabPageLogs.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageVirus;
        private System.Windows.Forms.TabPage tabPageAntivirus;
        private System.Windows.Forms.TabPage tabPageLogs;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.Label lblVirusStatus;
        private System.Windows.Forms.Button btnSlowComputer;
        private System.Windows.Forms.Button btnEncryptFiles;
        private System.Windows.Forms.Button btnCreateFiles;
        private System.Windows.Forms.Button btnDeleteFile;
        private System.Windows.Forms.Label lblAntivirusStatus;
        private System.Windows.Forms.ListBox lstScanResults;
        private System.Windows.Forms.Button btnScanSystem;
        private System.Windows.Forms.Button btnRemoveVirus;
        private System.Windows.Forms.Button btnQuarantineFile;
        private System.Windows.Forms.TextBox txtLogs;
        private System.Windows.Forms.Button btnClearLogs;
        private System.Windows.Forms.Button btnSaveLogs;
        private System.Windows.Forms.ToolStripProgressBar progressBar;
        private System.Windows.Forms.Button btnSystemInfo;
    }
}