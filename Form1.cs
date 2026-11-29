using System.Globalization;
using System.Speech.Recognition;
using System.Speech.Synthesis;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        private SpeechSynthesizer sentez = new SpeechSynthesizer();
        private SpeechRecognitionEngine tanima;

        public Form1()
        {
            InitializeComponent();

            btnBaslat.Click += btnBaslat_Click;
            btnDuraklat.Click += btnDuraklat_Click;
            btnDurdur.Click += btnDurdur_Click;
            btnTemizle.Click += btnTemizle_Click;
            btnDinle.Click += btnDinle_Click;
            btnDinlemeyiDurdur.Click += btnDinlemeyiDurdur_Click;
            sentez.SpeakCompleted += Sentez_SpeakCompleted;

            FormClosing += (s, e) =>
            {
                sentez.Dispose();
                tanima?.Dispose();
            };
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbOkunacak.Text))
            {
                MessageBox.Show("Lütfen okunacak bir metin yazın.");
                return;
            }

            sentez.SpeakAsync(rtbOkunacak.Text);
            lblDurum.Text = "Durum: Konuşuluyor...";
        }

        private void btnDuraklat_Click(object sender, EventArgs e)
        {
            if (sentez.State == SynthesizerState.Speaking)
            {
                sentez.Pause();
                lblDurum.Text = "Durum: Duraklatıldı";
                btnDuraklat.Text = "Devam Et";
            }
            else if (sentez.State == SynthesizerState.Paused)
            {
                sentez.Resume();
                lblDurum.Text = "Durum: Konuşuluyor...";
                btnDuraklat.Text = "Duraklat";
            }
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            if (sentez.State == SynthesizerState.Paused)
            {
                sentez.Resume();
            }
            sentez.SpeakAsyncCancelAll();
            btnDuraklat.Text = "Duraklat";
            lblDurum.Text = "Durum: Hazır";
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            btnDurdur_Click(sender, e);
            rtbOkunacak.Clear();
        }

        private void Sentez_SpeakCompleted(object sender, SpeakCompletedEventArgs e)
        {
            lblDurum.Text = "Durum: Hazır";
            btnDuraklat.Text = "Duraklat";
        }

        private void btnDinle_Click(object sender, EventArgs e)
        {
            try
            {
                if (tanima == null)
                {
                    tanima = new SpeechRecognitionEngine(new CultureInfo("en-US"));
                    tanima.SetInputToDefaultAudioDevice();
                    tanima.LoadGrammar(new DictationGrammar());
                    tanima.SpeechRecognized += Tanima_SpeechRecognized;
                }

                tanima.RecognizeAsync(RecognizeMode.Multiple);
                lblDurum.Text = "Durum: Dinleniyor...";
                btnDinle.Enabled = false;
            }
            catch (InvalidOperationException)
            {
                tanima?.Dispose();
                tanima = null;
                MessageBox.Show("Mikrofon bulunamadı. Mikrofonun takılı ve izinlerin açık olduğundan emin olun.");
                lblDurum.Text = "Durum: Hazır";
            }
            catch (ArgumentException)
            {
                tanima?.Dispose();
                tanima = null;
                MessageBox.Show("Bu bilgisayarda İngilizce (en-US) konuşma tanıma motoru yüklü değil.");
                lblDurum.Text = "Durum: Hazır";
            }
            catch (Exception ex)
            {
                tanima?.Dispose();
                tanima = null;
                MessageBox.Show("Konuşma tanıma başlatılamadı: " + ex.Message);
                lblDurum.Text = "Durum: Hazır";
            }
        }

        private void btnDinlemeyiDurdur_Click(object sender, EventArgs e)
        {
            if (tanima != null)
            {
                tanima.RecognizeAsyncCancel();
            }
            btnDinle.Enabled = true;
            lblDurum.Text = "Durum: Hazır";
        }

        private void Tanima_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            
            Invoke(() =>
            {
                rtbSonuc.AppendText(e.Result.Text + Environment.NewLine);
            });
        }
    }
}