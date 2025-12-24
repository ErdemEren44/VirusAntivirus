// Bu proje eğitim amaçlıdır.
// Gerçek zararlı yazılım içermez.
// CPU ve RAM kullanımı simülasyon olarak modellenmiştir.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VirusSimulator
{
    public partial class MainForm : Form
    {
        // Simülasyon kontrol alanları
        private CancellationTokenSource _cpuCts;
        private CancellationTokenSource _ramCts;
        private Task _cpuTask;
        private Task _ramTask;
        private volatile bool _running;

        // RAM simülasyonu için tahsis edilen bloklar
        private readonly List<byte[]> _ramBlocks = new List<byte[]>();

        // Simülasyon "virüs benzeri" davranış parametreleri
        private int _intensity = 60; // 10-100 arası kullanıcı kontrolü
        private string _mode = "Idle"; // Idle, Active, Stealth

        // RAM blok boyutu ve üst sınır (MB)
        private const int RamBlockSizeMb = 10;
        private const int MaxRamMb = 200;

        public MainForm()
        {
            InitializeComponent();
            UpdateUi(() =>
            {
                lblStatus.Text = "Durum: Hazır";
                cpuProgressBar.Value = 0;
                ramProgressBar.Value = 0;
                btnStop.Enabled = false;
                btnStart.Enabled = true;
                lblMode.Text = "Mod: Bekleme";
                lblIntensity.Text = $"Yoğunluk: {_intensity}";
                // TrackBar varsayılanı Designer'da 60
            });
        }

        // Başlat butonu
        private void btnStart_Click(object sender, EventArgs e)
        {
            StartSimulation();
        }

        // Durdur butonu
        private void btnStop_Click(object sender, EventArgs e)
        {
            StopSimulation();
        }

        // Simülasyonu başlatır: CPU ve RAM görevlerini arka planda çalıştırır
        private void StartSimulation()
        {
            if (_running) return;
            _running = true;

            _cpuCts = new CancellationTokenSource();
            _ramCts = new CancellationTokenSource();

            UpdateUi(() =>
            {
                lblStatus.Text = "Durum: Simülasyon Çalışıyor";
                btnStart.Enabled = false;
                btnStop.Enabled = true;
                lstLog.Items.Clear();
                AppendLog("Simülasyon başlatıldı");
                timerMode.Enabled = true;
                timerLog.Enabled = true;
            });

            // CPU ve RAM simülasyonunu başlat
            _cpuTask = Task.Run(() => SimulateCpuAsync(_cpuCts.Token));
            _ramTask = Task.Run(() => SimulateRamAsync(_ramCts.Token));
        }

        // Simülasyonu durdurur ve tüm kaynakları serbest bırakır
        private void StopSimulation()
        {
            if (!_running) return;
            _running = false;

            try { _cpuCts?.Cancel(); } catch { /* yoksay */ }
            try { _ramCts?.Cancel(); } catch { /* yoksay */ }

            try { _cpuTask?.Wait(1500); } catch { /* yoksay */ }
            try { _ramTask?.Wait(1500); } catch { /* yoksay */ }

            // RAM bloklarını temizle ve GC'yi uyar
            _ramBlocks.Clear();
            GC.Collect();
            GC.WaitForPendingFinalizers();

            UpdateUi(() =>
            {
                cpuProgressBar.Value = 0;
                ramProgressBar.Value = 0;
                lblStatus.Text = "Durum: Durduruldu (Kaynaklar serbest bırakıldı)";
                btnStart.Enabled = true;
                btnStop.Enabled = false;
                timerMode.Enabled = false;
                timerLog.Enabled = false;
                AppendLog("Simülasyon durduruldu, kaynaklar serbest");
            });
        }

        // CPU kullanımını simüle eden arka plan metodu
        private async Task SimulateCpuAsync(CancellationToken ct)
        {
            // Hedef CPU yüzdesi dalgalı bir şekilde 20-90 arası gezinir
            int simulatedCpu = 40;
            int direction = 1;

            var rnd = new Random();

            while (!ct.IsCancellationRequested)
            {
                // Yüzdeyi küçük adımlarla değiştir
                simulatedCpu += direction * rnd.Next(1, 5);
                if (simulatedCpu >= 90) { simulatedCpu = 90; direction = -1; }
                if (simulatedCpu <= 20) { simulatedCpu = 20; direction = 1; }

                // Mod ve yoğunluğa göre hedef CPU ayarı
                int baseTarget = _mode == "Active" ? 70 : (_mode == "Stealth" ? 30 : 45);
                int intensityBoost = (_intensity - 50) / 2; // -25..+25 arası
                int targetCpu = Math.Max(10, Math.Min(95, (simulatedCpu + baseTarget + intensityBoost) / 2));

                // Active modda nadir "ani yükselme" (spike)
                if (_mode == "Active" && rnd.Next(0, 8) == 0)
                {
                    targetCpu = Math.Min(95, targetCpu + rnd.Next(5, 15));
                    AppendLog("Aktif mod: CPU ani yükselme (simüle)");
                }

                // 1000 ms'lik periyot içinde "busy" ve "idle" süreleri
                int periodMs = 800; // daha kısa periyotla daha akıcı görsel
                int busyMs = (int)(periodMs * (targetCpu / 100.0));
                int idleMs = Math.Max(0, periodMs - busyMs);

                // Busy bölüm: anlamsız hesaplamalarla CPU çalıştır
                var sw = Stopwatch.StartNew();
                double x = 0;
                while (sw.ElapsedMilliseconds < busyMs && !ct.IsCancellationRequested)
                {
                    // Basit matematiksel işlemler
                    for (int i = 1; i < 2000; i++)
                    {
                        x += Math.Sqrt(i) * Math.Sin(i);
                    }
                }

                // UI'ı güncelle (progress bar ve label)
                UpdateUi(() =>
                {
                    cpuProgressBar.Value = targetCpu;
                    lblCpu.Text = $"CPU: %{targetCpu}";
                });

                // Idle bölüm: bekle
                try
                {
                    await Task.Delay(idleMs, ct);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }

            // Çıkışta UI'ı güvenli bir duruma getir
            UpdateUi(() =>
            {
                if (!_running)
                {
                    cpuProgressBar.Value = 0;
                    lblCpu.Text = "CPU: %0";
                }
            });
        }

        // RAM kullanımını simüle eden arka plan metodu
        private async Task SimulateRamAsync(CancellationToken ct)
        {
            int currentMb = 0;
            bool increasing = true;

            while (!ct.IsCancellationRequested)
            {
                // Yoğunluk bazlı dinamik üst sınır
                int dynamicMax = Math.Max(RamBlockSizeMb * 2, (int)(MaxRamMb * (_intensity / 100.0)));

                if (increasing)
                {
                    // RAM blok tahsisi
                    if (currentMb + RamBlockSizeMb <= dynamicMax)
                    {
                        try
                        {
                            var block = new byte[RamBlockSizeMb * 1024 * 1024];
                            // Blok içine erişerek "gerçek tahsisi" sağla
                            for (int i = 0; i < block.Length; i += 1024 * 1024)
                            {
                                block[i] = 1;
                            }
                            _ramBlocks.Add(block);
                            currentMb += RamBlockSizeMb;
                            if (_mode == "Active")
                            {
                                AppendLog($"RAM tahsisi +{RamBlockSizeMb}MB (simüle)");
                            }
                        }
                        catch (OutOfMemoryException)
                        {
                            // Üst sınırı zorlamadan duruma göre azaltmaya geç
                            increasing = false;
                        }
                    }
                    else
                    {
                        // Üst sınırdayız, azaltmaya geç
                        increasing = false;
                    }
                }
                else
                {
                    // RAM blok serbest bırakma
                    if (_ramBlocks.Count > 0)
                    {
                        // Son bloktan başlayarak kaldır
                        int removeCount = Math.Min(1, _ramBlocks.Count);
                        for (int i = 0; i < removeCount; i++)
                        {
                            _ramBlocks.RemoveAt(_ramBlocks.Count - 1);
                            currentMb = Math.Max(0, currentMb - RamBlockSizeMb);
                        }
                        // GC'yi nazikçe uyar
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        if (_mode != "Active")
                        {
                            AppendLog($"RAM serbest -{RamBlockSizeMb}MB (simüle)");
                        }
                    }
                    else
                    {
                        increasing = true;
                    }
                }

                // İlerleme güncellemesi
                int percent = (int)(currentMb * 100.0 / dynamicMax);
                percent = Math.Max(0, Math.Min(100, percent));

                UpdateUi(() =>
                {
                    ramProgressBar.Value = percent;
                    lblRam.Text = $"RAM: {currentMb}MB / {dynamicMax}MB (%{percent})";
                });

                try
                {
                    int delay = _mode == "Active" ? 250 : (_mode == "Stealth" ? 450 : 350);
                    await Task.Delay(delay, ct);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }

            // Çıkışta RAM'i temizle
            _ramBlocks.Clear();
            GC.Collect();
            GC.WaitForPendingFinalizers();

            UpdateUi(() =>
            {
                if (!_running)
                {
                    ramProgressBar.Value = 0;
                    lblRam.Text = $"RAM: 0MB / {MaxRamMb}MB (%0)";
                }
            });
        }

        // UI güncellemesini thread-safe şekilde yapar
        private void UpdateUi(Action action)
        {
            if (InvokeRequired)
            {
                try { BeginInvoke(action); } catch { /* yoksay */ }
            }
            else
            {
                action();
            }
        }

        // Yoğunluk kontrolü
        private void tbIntensity_ValueChanged(object sender, EventArgs e)
        {
            _intensity = tbIntensity.Value;
            UpdateUi(() =>
            {
                lblIntensity.Text = $"Yoğunluk: {_intensity}";
            });
        }

        // Modu periyodik olarak değiştir
        private void timerMode_Tick(object sender, EventArgs e)
        {
            _mode = _mode switch
            {
                "Idle" => "Active",
                "Active" => "Stealth",
                _ => "Idle"
            };
            UpdateUi(() =>
            {
                lblMode.Text = _mode switch
                {
                    "Active" => "Mod: Aktif",
                    "Stealth" => "Mod: Gizli",
                    _ => "Mod: Bekleme"
                };
            });
            AppendLog($"Mod değişti: {_mode}");
        }

        // Periyodik sahte günlük satırları
        private void timerLog_Tick(object sender, EventArgs e)
        {
            var messages = _mode switch
            {
                "Active" => new[]
                {
                    "Yük etkin: CPU yoğun işlem (simüle)",
                    "Bellek genişletiliyor (simüle)",
                    "Paketi çalıştırma denemesi (simüle)"
                },
                "Stealth" => new[]
                {
                    "Gizli bekleme: düşük aktivite (simüle)",
                    "İz bırakmamaya çalışıyor (simüle)",
                    "Kaynak kullanımı dengeleniyor (simüle)"
                },
                _ => new[]
                {
                    "Bekleme: sistem izleniyor (simüle)",
                    "Periyodik kontrol (simüle)",
                    "Hazır durumda (simüle)"
                }
            };
            var rnd = new Random();
            AppendLog(messages[rnd.Next(messages.Length)]);
        }

        // Log ekleme yardımcı metodu
        private void AppendLog(string message)
        {
            string line = $"[{DateTime.Now:HH:mm:ss}] {message}";
            UpdateUi(() =>
            {
                lstLog.Items.Add(line);
                // Çok büyümesini engelle
                if (lstLog.Items.Count > 100)
                {
                    lstLog.Items.RemoveAt(0);
                }
                // Otomatik seçimi kaldır
                lstLog.SelectedIndex = -1;
            });
        }
    }
}
