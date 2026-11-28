namespace YMH219_SpeechApp
{
    partial class Form1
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

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            rtbOkunacak = new RichTextBox();
            btnBaslat = new Button();
            btnDuraklat = new Button();
            btnDurdur = new Button();
            btnTemizle = new Button();
            label2 = new Label();
            rtbSonuc = new RichTextBox();
            btnDinle = new Button();
            btnDinlemeyiDurdur = new Button();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(46, 36);
            label1.Name = "label1";
            label1.Size = new Size(118, 20);
            label1.TabIndex = 0;
            label1.Text = "Metni Sese Çevir\r\n";
            // 
            // rtbOkunacak
            // 
            rtbOkunacak.Location = new Point(51, 87);
            rtbOkunacak.Name = "rtbOkunacak";
            rtbOkunacak.Size = new Size(705, 54);
            rtbOkunacak.TabIndex = 1;
            rtbOkunacak.Text = "";
            // 
            // btnBaslat
            // 
            btnBaslat.Location = new Point(51, 168);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(94, 29);
            btnBaslat.TabIndex = 2;
            btnBaslat.Text = "Başlat";
            btnBaslat.UseVisualStyleBackColor = true;
            // 
            // btnDuraklat
            // 
            btnDuraklat.Location = new Point(247, 168);
            btnDuraklat.Name = "btnDuraklat";
            btnDuraklat.Size = new Size(94, 29);
            btnDuraklat.TabIndex = 3;
            btnDuraklat.Text = "Duraklat";
            btnDuraklat.UseVisualStyleBackColor = true;
            // 
            // btnDurdur
            // 
            btnDurdur.Location = new Point(450, 168);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(94, 29);
            btnDurdur.TabIndex = 4;
            btnDurdur.Text = "Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(662, 168);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(94, 29);
            btnTemizle.TabIndex = 5;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(51, 223);
            label2.Name = "label2";
            label2.Size = new Size(118, 20);
            label2.TabIndex = 6;
            label2.Text = "Sesi Metne Çevir";
            // 
            // rtbSonuc
            // 
            rtbSonuc.Location = new Point(51, 259);
            rtbSonuc.Name = "rtbSonuc";
            rtbSonuc.Size = new Size(703, 53);
            rtbSonuc.TabIndex = 7;
            rtbSonuc.Text = "";
            // 
            // btnDinle
            // 
            btnDinle.Location = new Point(51, 344);
            btnDinle.Name = "btnDinle";
            btnDinle.Size = new Size(290, 29);
            btnDinle.TabIndex = 8;
            btnDinle.Text = "Dinlemeyi Başlat";
            btnDinle.UseVisualStyleBackColor = true;
            // 
            // btnDinlemeyiDurdur
            // 
            btnDinlemeyiDurdur.Location = new Point(450, 344);
            btnDinlemeyiDurdur.Name = "btnDinlemeyiDurdur";
            btnDinlemeyiDurdur.Size = new Size(304, 29);
            btnDinlemeyiDurdur.TabIndex = 9;
            btnDinlemeyiDurdur.Text = "Dinlemeyi Durdur";
            btnDinlemeyiDurdur.UseVisualStyleBackColor = true;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(51, 397);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(96, 20);
            lblDurum.TabIndex = 10;
            lblDurum.Text = "Durum: Hazır";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblDurum);
            Controls.Add(btnDinlemeyiDurdur);
            Controls.Add(btnDinle);
            Controls.Add(rtbSonuc);
            Controls.Add(label2);
            Controls.Add(btnTemizle);
            Controls.Add(btnDurdur);
            Controls.Add(btnDuraklat);
            Controls.Add(btnBaslat);
            Controls.Add(rtbOkunacak);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Speech App";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private RichTextBox rtbOkunacak;
        private Button btnBaslat;
        private Button btnDuraklat;
        private Button btnDurdur;
        private Button btnTemizle;
        private Label label2;
        private RichTextBox rtbSonuc;
        private Button btnDinle;
        private Button btnDinlemeyiDurdur;
        private Label lblDurum;
    }
}
