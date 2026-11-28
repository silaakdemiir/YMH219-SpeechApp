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
    }
}