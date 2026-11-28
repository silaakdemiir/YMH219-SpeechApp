using System.Speech.Synthesis;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        private SpeechSynthesizer sentez = new SpeechSynthesizer();

        public Form1()
        {
            InitializeComponent();

            btnBaslat.Click += btnBaslat_Click;
            btnDuraklat.Click += btnDuraklat_Click;
            btnDurdur.Click += btnDurdur_Click;
            btnTemizle.Click += btnTemizle_Click;
            sentez.SpeakCompleted += Sentez_SpeakCompleted;
            FormClosing += (s, e) => sentez.Dispose();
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
    }
}