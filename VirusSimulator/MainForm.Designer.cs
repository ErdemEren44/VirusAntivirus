// Bu proje eğitim amaçlıdır.
// Gerçek zararlı yazılım içermez.
// CPU ve RAM kullanımı simülasyon olarak modellenmiştir.
using System.Windows.Forms;

namespace VirusSimulator
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        private Button btnStart;
        private Button btnStop;
        private ProgressBar cpuProgressBar;
        private ProgressBar ramProgressBar;
        private Label lblStatus;
        private Label lblCpu;
        private Label lblRam;
        private Label lblMode;
        private Label lblIntensity;
        private TrackBar tbIntensity;
        private ListBox lstLog;
        private System.Windows.Forms.Timer timerMode;
        private System.Windows.Forms.Timer timerLog;

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            this.Text = "Virüs Simülasyonu (Eğitim Amaçlı)";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new System.Drawing.Size(560, 420);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Başlat butonu
            btnStart = new Button();
            btnStart.Text = "Başlat";
            btnStart.Width = 110;
            btnStart.Height = 34;
            btnStart.Left = 20;
            btnStart.Top = 20;
            btnStart.Click += btnStart_Click;

            // Durdur butonu
            btnStop = new Button();
            btnStop.Text = "Durdur";
            btnStop.Width = 110;
            btnStop.Height = 34;
            btnStop.Left = btnStart.Right + 15;
            btnStop.Top = btnStart.Top;
            btnStop.Click += btnStop_Click;

            // Durum label
            lblStatus = new Label();
            lblStatus.Text = "Durum: Hazır";
            lblStatus.AutoSize = true;
            lblStatus.Left = btnStop.Right + 20;
            lblStatus.Top = btnStart.Top + 8;

            // Mod label
            lblMode = new Label();
            lblMode.Text = "Mod: Bekleme";
            lblMode.AutoSize = true;
            lblMode.Left = 20;
            lblMode.Top = 62;

            // CPU label
            lblCpu = new Label();
            lblCpu.Text = "CPU: %0";
            lblCpu.AutoSize = true;
            lblCpu.Left = 20;
            lblCpu.Top = 90;

            // CPU progress bar
            cpuProgressBar = new ProgressBar();
            cpuProgressBar.Left = 20;
            cpuProgressBar.Top = lblCpu.Bottom + 6;
            cpuProgressBar.Width = this.ClientSize.Width - 40;
            cpuProgressBar.Height = 24;
            cpuProgressBar.Minimum = 0;
            cpuProgressBar.Maximum = 100;

            // RAM label
            lblRam = new Label();
            lblRam.Text = $"RAM: 0MB / {MaxRamMb}MB (%0)";
            lblRam.AutoSize = true;
            lblRam.Left = 20;
            lblRam.Top = cpuProgressBar.Bottom + 20;

            // RAM progress bar
            ramProgressBar = new ProgressBar();
            ramProgressBar.Left = 20;
            ramProgressBar.Top = lblRam.Bottom + 6;
            ramProgressBar.Width = this.ClientSize.Width - 40;
            ramProgressBar.Height = 24;
            ramProgressBar.Minimum = 0;
            ramProgressBar.Maximum = 100;

            // Yoğunluk label
            lblIntensity = new Label();
            lblIntensity.Text = "Yoğunluk: 60";
            lblIntensity.AutoSize = true;
            lblIntensity.Left = 20;
            lblIntensity.Top = ramProgressBar.Bottom + 20;

            // Yoğunluk trackbar
            tbIntensity = new TrackBar();
            tbIntensity.Left = 20;
            tbIntensity.Top = lblIntensity.Bottom + 6;
            tbIntensity.Width = this.ClientSize.Width - 40;
            tbIntensity.Minimum = 10;
            tbIntensity.Maximum = 100;
            tbIntensity.TickFrequency = 10;
            tbIntensity.Value = 60;
            tbIntensity.SmallChange = 5;
            tbIntensity.LargeChange = 10;
            tbIntensity.Scroll += tbIntensity_ValueChanged;
            tbIntensity.ValueChanged += tbIntensity_ValueChanged;

            // Log listesi
            lstLog = new ListBox();
            lstLog.Left = 20;
            lstLog.Top = tbIntensity.Bottom + 20;
            lstLog.Width = this.ClientSize.Width - 40;
            lstLog.Height = this.ClientSize.Height - lstLog.Top - 20;

            // Mod değişim ve log timerları
            components = components ?? new System.ComponentModel.Container();
            timerMode = new System.Windows.Forms.Timer(components);
            timerMode.Interval = 5000;
            timerMode.Tick += timerMode_Tick;

            timerLog = new System.Windows.Forms.Timer(components);
            timerLog.Interval = 2000;
            timerLog.Tick += timerLog_Tick;

            // Kontrolleri forma ekle
            this.Controls.Add(btnStart);
            this.Controls.Add(btnStop);
            this.Controls.Add(lblStatus);
            this.Controls.Add(lblMode);
            this.Controls.Add(lblCpu);
            this.Controls.Add(cpuProgressBar);
            this.Controls.Add(lblRam);
            this.Controls.Add(ramProgressBar);
            this.Controls.Add(lblIntensity);
            this.Controls.Add(tbIntensity);
            this.Controls.Add(lstLog);
        }

        #endregion
    }
}
