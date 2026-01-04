using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;

namespace VirusAntivirusSimulation
{
    public partial class MainForm : Form
    {
        private List<string> logEntries = new List<string>();
        private List<string> simulatedViruses = new List<string>();
        private string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        private string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        private string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            AddLog("Uygulama başlatıldı.");
            InitializeSimulatedViruses();
        }

        private void InitializeSimulatedViruses()
        {
            simulatedViruses.Add(Path.Combine(documentsPath, "test_virus_simulation.txt"));
            simulatedViruses.Add(Path.Combine(desktopPath, "dangerous_file.exe.simulated"));
            simulatedViruses.Add(Path.Combine(appDataPath, "malware_temp.simulated"));
            simulatedViruses.Add(Path.Combine(Path.GetTempPath(), "fake_virus.dll.simulated"));
        }

        private void AddLog(string message)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string logEntry = $"[{timestamp}] {message}";

            logEntries.Add(logEntry);

            // Log sekmesindeki TextBox'ı güncelle
            if (txtLogs != null)
            {
                txtLogs.AppendText(logEntry + Environment.NewLine);
            }

            // Status bar'ı güncelle
            UpdateStatus(message);
        }

        private void UpdateStatus(string message)
        {
            if (lblStatus != null)
            {
                lblStatus.Text = message;
            }
        }

        private void UpdateProgress(int value)
        {
            if (progressBar != null)
            {
                progressBar.Value = value;
            }
        }

        #region Virüs Simülasyonu Bölümü
        private void btnCreateFiles_Click(object sender, EventArgs e)
        {
            try
            {
                AddLog("Çok sayıda dosya oluşturma simülasyonu başlatılıyor...");
                lblVirusStatus.Text = "Durum: Dosya oluşturuluyor...";

                // Simülasyon: Masaüstüne çok sayıda dosya oluştur
                string virusFolder = Path.Combine(desktopPath, "VirusSimulation_Files");
                Directory.CreateDirectory(virusFolder);

                for (int i = 1; i <= 50; i++)
                {
                    string filePath = Path.Combine(virusFolder, $"junk_file_{i}.txt");
                    File.WriteAllText(filePath, $"Bu dosya virüs simülasyonu tarafından oluşturuldu. #{i}");

                    // İlerleme çubuğunu güncelle
                    UpdateProgress((i * 100) / 50);
                    Application.DoEvents();
                }

                AddLog($"50 adet sahte dosya oluşturuldu: {virusFolder}");
                lblVirusStatus.Text = "Durum: 50 dosya oluşturuldu";

                MessageBox.Show("50 adet sahte dosya oluşturuldu. Bu bir simülasyondur!", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                AddLog($"Hata: {ex.Message}");
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UpdateProgress(0);
            }
        }

        private void btnSlowComputer_Click(object sender, EventArgs e)
        {
            try
            {
                AddLog("Sistem yavaşlatma simülasyonu başlatılıyor...");
                lblVirusStatus.Text = "Durum: Sistem yavaşlatılıyor...";

                // CPU kullanımını artıran simülasyon (kısa süreli)
                Task.Run(() =>
                {
                    this.Invoke(new Action(() =>
                    {
                        UpdateProgress(50);
                    }));

                    // Kısa bir CPU yoğun işlem
                    DateTime endTime = DateTime.Now.AddSeconds(3);
                    while (DateTime.Now < endTime)
                    {
                        // Hafif bir CPU kullanımı
                        double result = Math.Sqrt(DateTime.Now.Ticks);
                    }

                    this.Invoke(new Action(() =>
                    {
                        UpdateProgress(100);
                        AddLog("Sistem yavaşlatma simülasyonu tamamlandı.");
                        lblVirusStatus.Text = "Durum: Sistem yavaşlatma simülasyonu tamamlandı";

                        MessageBox.Show("Sistem yavaşlatma simülasyonu tamamlandı. Gerçek bir virüs değildir!",
                            "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        UpdateProgress(0);
                    }));
                });
            }
            catch (Exception ex)
            {
                AddLog($"Hata: {ex.Message}");
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEncryptFiles_Click(object sender, EventArgs e)
        {
            try
            {
                AddLog("Dosya şifreleme simülasyonu başlatılıyor...");
                lblVirusStatus.Text = "Durum: Dosyalar şifreleniyor...";

                // Simülasyon: Birkaç dosya oluştur ve "şifreli" gibi göster
                string testFolder = Path.Combine(documentsPath, "Encryption_Simulation");
                Directory.CreateDirectory(testFolder);

                for (int i = 1; i <= 5; i++)
                {
                    string originalFile = Path.Combine(testFolder, $"document_{i}.txt");
                    string encryptedFile = Path.Combine(testFolder, $"document_{i}.encrypted");

                    // Orijinal dosyayı oluştur
                    File.WriteAllText(originalFile, $"Bu orijinal belge #{i}. Şifreleme simülasyonu yapılıyor.");

                    // "Şifrelenmiş" dosyayı oluştur (basit bir simülasyon)
                    string fakeEncryptedContent = Convert.ToBase64String(Encoding.UTF8.GetBytes($"ŞİFRELENMİŞ İÇERİK #{i} - Bu sadece bir simülasyondur!"));
                    File.WriteAllText(encryptedFile, fakeEncryptedContent);

                    UpdateProgress((i * 100) / 5);
                    Application.DoEvents();
                }

                AddLog($"5 adet dosya şifreleme simülasyonu tamamlandı: {testFolder}");
                lblVirusStatus.Text = "Durum: Dosya şifreleme simülasyonu tamamlandı";

                MessageBox.Show("Dosya şifreleme simülasyonu tamamlandı. Gerçek dosyalarınız şifrelenmedi!",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                AddLog($"Hata: {ex.Message}");
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UpdateProgress(0);
            }
        }

        private void btnDeleteFile_Click(object sender, EventArgs e)
        {
            try
            {
                AddLog("Dosya silme simülasyonu başlatılıyor...");
                lblVirusStatus.Text = "Durum: Test dosyası siliniyor...";

                // Önce bir test dosyası oluştur
                string testFile = Path.Combine(Path.GetTempPath(), "test_file_to_delete.txt");
                File.WriteAllText(testFile, "Bu dosya silinecek test dosyasıdır.");

                // Sonra sil
                File.Delete(testFile);

                AddLog($"Test dosyası silindi: {testFile}");
                lblVirusStatus.Text = "Durum: Test dosyası silindi";

                MessageBox.Show("Test dosyası başarıyla silindi. Bu bir simülasyondur!",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                AddLog($"Hata: {ex.Message}");
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSystemInfo_Click(object sender, EventArgs e)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("=== SİSTEM BİLGİLERİ ===");
                sb.AppendLine($"İşletim Sistemi: {Environment.OSVersion}");
                sb.AppendLine($"64-bit İşletim Sistemi: {Environment.Is64BitOperatingSystem}");
                sb.AppendLine($"Kullanıcı Adı: {Environment.UserName}");
                sb.AppendLine($"Bilgisayar Adı: {Environment.MachineName}");
                sb.AppendLine($"İşlemci Sayısı: {Environment.ProcessorCount}");
                sb.AppendLine($"Sistem Dizini: {Environment.SystemDirectory}");
                sb.AppendLine($"Çalışma Süresi: {Environment.TickCount / 1000 / 60} dakika");
                sb.AppendLine($"Masaüstü Yolu: {desktopPath}");

                AddLog("Sistem bilgileri görüntülendi.");
                MessageBox.Show(sb.ToString(), "Sistem Bilgileri", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                AddLog($"Hata (Sistem Bilgisi): {ex.Message}");
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Antivirüs Bölümü
        private void btnScanSystem_Click(object sender, EventArgs e)
        {
            try
            {
                AddLog("Sistem taraması başlatılıyor...");
                lblAntivirusStatus.Text = "Durum: Sistem taranıyor...";
                lstScanResults.Items.Clear();

                // Simüle edilmiş virüsleri tarama
                int foundCount = 0;

                for (int i = 0; i < simulatedViruses.Count; i++)
                {
                    string virusPath = simulatedViruses[i];

                    // Rastgele "bulunan" virüs simülasyonu
                    Random rnd = new Random();
                    if (rnd.Next(0, 100) > 30) // %70 olasılıkla virüs bul
                    {
                        foundCount++;
                        string scanResult = $"[VIRÜS BULUNDU] {virusPath} (Simüle edilmiş tehdit)";
                        lstScanResults.Items.Add(scanResult);

                        // Sahte bir virüs dosyası oluştur (eğer yoksa)
                        if (!File.Exists(virusPath))
                        {
                            File.WriteAllText(virusPath, $"Bu simüle edilmiş bir virüs dosyasıdır. #{foundCount}\nOluşturulma: {DateTime.Now}");
                        }
                    }

                    UpdateProgress(((i + 1) * 100) / simulatedViruses.Count);
                    Application.DoEvents();
                    System.Threading.Thread.Sleep(200); // Tarama efekti için bekle
                }

                // Rastgele ek tehditler ekle
                Random random = new Random();
                for (int i = 0; i < 3; i++)
                {
                    if (random.Next(0, 100) > 50)
                    {
                        string fakePath = $"C:\\Windows\\System32\\fake_threat_{i}.dll.simulated";
                        lstScanResults.Items.Add($"[POTANSİYEL TEHDİT] {fakePath}");
                        foundCount++;
                    }
                }

                AddLog($"Sistem taraması tamamlandı. {foundCount} tehdit bulundu.");
                lblAntivirusStatus.Text = $"Son tarama: {DateTime.Now:HH:mm:ss} - {foundCount} tehdit bulundu";

                if (foundCount > 0)
                {
                    MessageBox.Show($"{foundCount} adet simüle edilmiş tehdit bulundu.", "Tarama Tamamlandı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Hiç tehdit bulunamadı. Sistem temiz.", "Tarama Tamamlandı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                AddLog($"Hata (Tarama): {ex.Message}");
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UpdateProgress(0);
            }
        }

        private void btnRemoveVirus_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstScanResults.SelectedIndex == -1)
                {
                    MessageBox.Show("Lütfen temizlemek için bir tehdit seçin.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string selectedItem = lstScanResults.SelectedItem.ToString();
                AddLog($"Virüs temizleme işlemi başlatılıyor: {selectedItem}");

                // Simüle edilmiş virüsü "temizle"
                if (selectedItem.Contains("(Simüle edilmiş tehdit)"))
                {
                    // Dosya yolunu çıkarmaya çalış
                    int startIndex = selectedItem.IndexOf("] ") + 2;
                    if (startIndex > 2)
                    {
                        string filePath = selectedItem.Substring(startIndex);
                        int simIndex = filePath.IndexOf(" (Simüle");
                        if (simIndex > 0)
                        {
                            filePath = filePath.Substring(0, simIndex);
                        }

                        if (File.Exists(filePath))
                        {
                            File.Delete(filePath);
                            AddLog($"Dosya silindi: {filePath}");
                        }
                    }
                }

                // Listedeki öğeyi kaldır
                lstScanResults.Items.RemoveAt(lstScanResults.SelectedIndex);

                AddLog("Virüs temizleme işlemi tamamlandı (simülasyon).");
                MessageBox.Show("Seçilen tehdit temizlendi. Bu bir simülasyondur!", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                AddLog($"Hata (Virüs Temizleme): {ex.Message}");
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuarantineFile_Click(object sender, EventArgs e)
        {
            try
            {
                AddLog("Karantina işlemi başlatılıyor...");

                // Karantina klasörü oluştur
                string quarantineFolder = Path.Combine(appDataPath, "VirusSimulation_Quarantine");
                Directory.CreateDirectory(quarantineFolder);

                // Simüle edilmiş bir dosyayı karantinaya al
                string testFile = Path.Combine(quarantineFolder, "quarantined_file.simulated");
                File.WriteAllText(testFile, $"Bu dosya karantinaya alınmıştır.\nTarih: {DateTime.Now}");

                AddLog($"Dosya karantinaya alındı: {testFile}");
                MessageBox.Show("Dosya karantinaya alındı (simülasyon).", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                AddLog($"Hata (Karantina): {ex.Message}");
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Log Bölümü
        private void btnSaveLogs_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                saveDialog.Title = "Logları Kaydet";
                saveDialog.FileName = $"virus_antivirus_log_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllLines(saveDialog.FileName, logEntries);
                    AddLog($"Loglar kaydedildi: {saveDialog.FileName}");
                    MessageBox.Show("Loglar başarıyla kaydedildi.", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                AddLog($"Hata (Log Kaydetme): {ex.Message}");
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearLogs_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tüm logları temizlemek istediğinize emin misiniz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                logEntries.Clear();
                txtLogs.Clear();
                AddLog("Loglar temizlendi.");
            }
        }
        #endregion
    }
}