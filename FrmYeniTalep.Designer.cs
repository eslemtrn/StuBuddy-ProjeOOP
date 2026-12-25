namespace ProjeOOP
{
    partial class FrmYeniTalep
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
            cmbDersAdi = new ComboBox();
            txtKonuBasligi = new TextBox();
            txtAciklama = new TextBox();
            btnKaydet = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // cmbDersAdi
            // 
            cmbDersAdi.FormattingEnabled = true;
            cmbDersAdi.Items.AddRange(new object[] { "Nesne Yönelimli Programlama", "", "", "Veri Yapıları", "", "", "Algoritmalar", "", "", "Ayrık Matematik", "", "", "Matematik" });
            cmbDersAdi.Location = new Point(548, 278);
            cmbDersAdi.Name = "cmbDersAdi";
            cmbDersAdi.Size = new Size(205, 28);
            cmbDersAdi.TabIndex = 0;
            // 
            // txtKonuBasligi
            // 
            txtKonuBasligi.Location = new Point(548, 347);
            txtKonuBasligi.Multiline = true;
            txtKonuBasligi.Name = "txtKonuBasligi";
            txtKonuBasligi.Size = new Size(205, 40);
            txtKonuBasligi.TabIndex = 1;
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(536, 433);
            txtAciklama.Multiline = true;
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Size = new Size(302, 164);
            txtAciklama.TabIndex = 2;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.DarkRed;
            btnKaydet.ForeColor = SystemColors.ControlLightLight;
            btnKaydet.Location = new Point(708, 620);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(212, 48);
            btnKaydet.TabIndex = 10;
            btnKaydet.Text = "Talep Oluştur ";
            btnKaydet.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Sans Serif Collection", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(307, 260);
            label1.Name = "label1";
            label1.Size = new Size(174, 102);
            label1.TabIndex = 11;
            label1.Text = "Ders Adı:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Sans Serif Collection", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(307, 328);
            label2.Name = "label2";
            label2.Size = new Size(235, 102);
            label2.TabIndex = 12;
            label2.Text = "Konu Başlığı:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Sans Serif Collection", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(307, 419);
            label3.Name = "label3";
            label3.Size = new Size(187, 102);
            label3.TabIndex = 13;
            label3.Text = "Açıklama:";
            // 
            // FrmYeniTalep
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            BackgroundImage = Properties.Resources.Gemini_Generated_Image_bc2e675573ff9e66;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1127, 803);
            ControlBox = false;
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnKaydet);
            Controls.Add(txtAciklama);
            Controls.Add(txtKonuBasligi);
            Controls.Add(cmbDersAdi);
            Name = "FrmYeniTalep";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmYeniTalep";
            Load += FrmYeniTalep_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbDersAdi;
        private TextBox txtKonuBasligi;
        private TextBox txtAciklama;
        private Button btnKaydet;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}