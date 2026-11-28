using System.Globalization;
using System.Speech.Recognition;
using System.Speech.Synthesis;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        private SpeechSynthesizer? _okuyucu;
        private SpeechRecognitionEngine? _taniyici;
        private bool _dinlemeAktif = false;

        private Label _lblAktifIslem = null!;
        private RichTextBox _rtbMetin = null!;

        private Button _btnOkuBaslat = null!;
        private Button _btnOkuDurdur = null!;
        private Button _btnTemizle = null!;

        private Button _btnDinleBaslat = null!;
        private Button _btnDinleDurdur = null!;

        public Form1()
        {
            InitializeComponent();
            ArayuzuKur();
            SentezleyiciyiHazirla();
            DurumGuncelle("Hazır (Beklemede)");
        }

        private void ArayuzuKur()
        {
            Text = "Speech-to-Text & Text-to-Speech - YMH219";
            ClientSize = new Size(780, 480);
            StartPosition = FormStartPosition.CenterScreen;

            _lblAktifIslem = new Label
            {
                Text = "Aktif İşlem: Hazır",
                Location = new Point(16, 14),
                Size = new Size(740, 28),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.DarkSlateBlue
            };

            var lblTts = new Label
            {
                Text = "Text-to-Speech (Metin Okuma):",
                Location = new Point(16, 52),
                Size = new Size(240, 22),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _btnOkuBaslat = new Button
            {
                Text = "Okumayı Başlat",
                Location = new Point(16, 78),
                Size = new Size(130, 34)
            };
            _btnOkuBaslat.Click += BtnOkuBaslat_Click;

            _btnOkuDurdur = new Button
            {
                Text = "Durdur",
                Location = new Point(154, 78),
                Size = new Size(110, 34)
            };
            _btnOkuDurdur.Click += BtnOkuDurdur_Click;

            _btnTemizle = new Button
            {
                Text = "Temizle",
                Location = new Point(272, 78),
                Size = new Size(110, 34)
            };
            _btnTemizle.Click += BtnTemizle_Click;

            var lblStt = new Label
            {
                Text = "Speech-to-Text (Mikrofon Dinleme):",
                Location = new Point(420, 52),
                Size = new Size(260, 22),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _btnDinleBaslat = new Button
            {
                Text = "Dinlemeyi Başlat",
                Location = new Point(420, 78),
                Size = new Size(140, 34)
            };
            _btnDinleBaslat.Click += BtnDinleBaslat_Click;

            _btnDinleDurdur = new Button
            {
                Text = "Dinlemeyi Durdur",
                Location = new Point(568, 78),
                Size = new Size(145, 34),
                Enabled = false
            };
            _btnDinleDurdur.Click += BtnDinleDurdur_Click;

            _rtbMetin = new RichTextBox
            {
                Location = new Point(16, 126),
                Size = new Size(748, 336),
                Font = new Font("Segoe UI", 11f),
                Text = "Sesli okutmak için buraya metin yazın veya mikrofonla konuşun..."
            };

            Controls.AddRange(new Control[]
            {
                _lblAktifIslem,
                lblTts, _btnOkuBaslat, _btnOkuDurdur, _btnTemizle,
                lblStt, _btnDinleBaslat, _btnDinleDurdur,
                _rtbMetin
            });
        }

        private void SentezleyiciyiHazirla()
        {
            try
            {
                _okuyucu = new SpeechSynthesizer();
                _okuyucu.SetOutputToDefaultAudioDevice();
                _okuyucu.SpeakCompleted += (_, _) =>
                {
                    if (!IsDisposed)
                    {
                        BeginInvoke(() => DurumGuncelle("Okuma tamamlandı (Hazır)"));
                    }
                };
            }
            catch (Exception ex)
            {
                HataGoster($"Ses sentezleme servisi başlatılamadı: {ex.Message}");
            }
        }

        private void BtnOkuBaslat_Click(object? sender, EventArgs e)
        {
            string metin = _rtbMetin.Text.Trim();
            if (string.IsNullOrWhiteSpace(metin))
            {
                HataGoster("Lütfen okutmak için bir metin girin.");
                return;
            }

            try
            {
                if (_okuyucu == null)
                {
                    SentezleyiciyiHazirla();
                }

                _okuyucu?.SpeakAsyncCancelAll();
                _okuyucu?.SpeakAsync(metin);
                DurumGuncelle("Metin Sesli Okunuyor (Text-to-Speech)");
            }
            catch (Exception ex)
            {
                HataGoster($"Metin okutulurken hata oluştu: {ex.Message}");
                DurumGuncelle("Hata (Okuma başarısız)");
            }
        }

        private void BtnOkuDurdur_Click(object? sender, EventArgs e)
        {
            try
            {
                _okuyucu?.SpeakAsyncCancelAll();
                DurumGuncelle("Okuma Durduruldu");
            }
            catch (Exception ex)
            {
                HataGoster($"Okuma durdurulurken hata oluştu: {ex.Message}");
            }
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            try
            {
                _okuyucu?.SpeakAsyncCancelAll();
                _rtbMetin.Clear();
                DurumGuncelle("Metin Temizlendi (Hazır)");
            }
            catch (Exception ex)
            {
                HataGoster($"Temizleme sırasında hata oluştu: {ex.Message}");
            }
        }

        private void BtnDinleBaslat_Click(object? sender, EventArgs e)
        {
            if (_dinlemeAktif)
            {
                return;
            }

            try
            {
                var recognizers = SpeechRecognitionEngine.InstalledRecognizers();
                if (recognizers.Count == 0)
                {
                    HataGoster("Sistemde yüklü konuşma tanıma dili/motoru bulunamadı. Windows ayarlarından konuşma paketi yüklü olduğundan emin olun.");
                    return;
                }

                var secilenDil = recognizers.FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName.Equals("tr", StringComparison.OrdinalIgnoreCase))
                    ?? recognizers.First();

                _taniyici = new SpeechRecognitionEngine(secilenDil.Culture);
                _taniyici.LoadGrammar(new DictationGrammar());
                _taniyici.SpeechRecognized += Taniyici_SpeechRecognized;
                _taniyici.RecognizeCompleted += Taniyici_RecognizeCompleted;
                _taniyici.SetInputToDefaultAudioDevice();

                _taniyici.RecognizeAsync(RecognizeMode.Multiple);
                _dinlemeAktif = true;
                _btnDinleBaslat.Enabled = false;
                _btnDinleDurdur.Enabled = true;

                DurumGuncelle($"Mikrofon Dinleniyor — Dil: {secilenDil.Culture.DisplayName} (Speech-to-Text)");
            }
            catch (Exception ex)
            {
                DinlemeyiTemizle();
                HataGoster($"Mikrofon veya konuşma tanıma servisine erişilemedi: {ex.Message}");
                DurumGuncelle("Hata (Mikrofon erişilemedi)");
            }
        }

        private void Taniyici_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(e.Result?.Text) || e.Result.Confidence < 0.25f)
            {
                return;
            }

            string algilanan = e.Result.Text;
            if (!IsDisposed)
            {
                BeginInvoke(() =>
                {
                    if (_rtbMetin.TextLength > 0 && !_rtbMetin.Text.EndsWith(" ") && !_rtbMetin.Text.EndsWith("\n"))
                    {
                        _rtbMetin.AppendText(" ");
                    }

                    _rtbMetin.AppendText(algilanan);
                });
            }
        }

        private void Taniyici_RecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
        {
            if (e.Error != null && !IsDisposed)
            {
                BeginInvoke(() =>
                {
                    DinlemeyiTemizle();
                    HataGoster($"Konuşma tanıma sırasında hata oluştu: {e.Error.Message}");
                    DurumGuncelle("Hata (Dinleme sonlandı)");
                });
            }
        }

        private void BtnDinleDurdur_Click(object? sender, EventArgs e)
        {
            DinlemeyiTemizle();
            DurumGuncelle("Mikrofon Dinleme Durduruldu");
        }

        private void DinlemeyiTemizle()
        {
            _dinlemeAktif = false;
            _btnDinleBaslat.Enabled = true;
            _btnDinleDurdur.Enabled = false;

            if (_taniyici != null)
            {
                try { _taniyici.RecognizeAsyncCancel(); } catch { }
                try { _taniyici.Dispose(); } catch { }
                _taniyici = null;
            }
        }

        private void DurumGuncelle(string durum)
        {
            _lblAktifIslem.Text = $"Aktif İşlem: {durum}";
        }

        private void HataGoster(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı / Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            DinlemeyiTemizle();

            if (_okuyucu != null)
            {
                try { _okuyucu.SpeakAsyncCancelAll(); } catch { }
                try { _okuyucu.Dispose(); } catch { }
                _okuyucu = null;
            }

            base.OnFormClosing(e);
        }
    }
}