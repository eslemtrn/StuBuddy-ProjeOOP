namespace ProjeOOP
{
    partial class FrmOgrenciPanel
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
            label1 = new Label();
            label2 = new Label();
            btnYardimAkisi = new Button();
            btnYenitalep = new Button();
            btnCalismaGruplari = new Button();
            btnRozetler = new Button();
            label3 = new Label();
            cmbDersFiltre = new ComboBox();
            dgvTalepler = new DataGridView();
            btnYardimTeklifEt = new Button();
            btnYardımıTamamla = new Button();
            btnGeriDon = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTalepler).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe Print", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.AntiqueWhite;
            label1.Location = new Point(12, 110);
            label1.Name = "label1";
            label1.Size = new Size(160, 50);
            label1.TabIndex = 0;
            label1.Text = "StuBuddy";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe Print", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.AntiqueWhite;
            label2.Location = new Point(3, 200);
            label2.Name = "label2";
            label2.Size = new Size(194, 30);
            label2.TabIndex = 1;
            label2.Text = "Yardımseverlik Puanı";
            label2.Click += label2_Click;
            // 
            // btnYardimAkisi
            // 
            btnYardimAkisi.Location = new Point(31, 253);
            btnYardimAkisi.Name = "btnYardimAkisi";
            btnYardimAkisi.Size = new Size(141, 29);
            btnYardimAkisi.TabIndex = 2;
            btnYardimAkisi.Text = "Yardım Akışı";
            btnYardimAkisi.UseVisualStyleBackColor = true;
            btnYardimAkisi.Click += btnYardimAkisi_Click;
            // 
            // btnYenitalep
            // 
            btnYenitalep.Location = new Point(31, 298);
            btnYenitalep.Name = "btnYenitalep";
            btnYenitalep.Size = new Size(141, 29);
            btnYenitalep.TabIndex = 3;
            btnYenitalep.Text = "Yeni Talep Aç";
            btnYenitalep.UseVisualStyleBackColor = true;
            btnYenitalep.Click += btnYenitalep_Click;
            // 
            // btnCalismaGruplari
            // 
            btnCalismaGruplari.Location = new Point(31, 344);
            btnCalismaGruplari.Name = "btnCalismaGruplari";
            btnCalismaGruplari.Size = new Size(141, 29);
            btnCalismaGruplari.TabIndex = 4;
            btnCalismaGruplari.Text = "Çalışma Grupları";
            btnCalismaGruplari.UseVisualStyleBackColor = true;
            btnCalismaGruplari.Click += btnCalismaGruplari_Click;
            // 
            // btnRozetler
            // 
            btnRozetler.Location = new Point(31, 389);
            btnRozetler.Name = "btnRozetler";
            btnRozetler.Size = new Size(141, 29);
            btnRozetler.TabIndex = 5;
            btnRozetler.Text = "Rozet ve Sertifika";
            btnRozetler.UseVisualStyleBackColor = true;
            btnRozetler.Click += btnRozetler_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Georgia", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label3.Location = new Point(450, 119);
            label3.Name = "label3";
            label3.Size = new Size(284, 32);
            label3.TabIndex = 6;
            label3.Text = "Açık Yardım Talepleri";
            // 
            // cmbDersFiltre
            // 
            cmbDersFiltre.FormattingEnabled = true;
            cmbDersFiltre.Location = new Point(795, 119);
            cmbDersFiltre.Name = "cmbDersFiltre";
            cmbDersFiltre.Size = new Size(200, 28);
            cmbDersFiltre.TabIndex = 7;
            cmbDersFiltre.Click += cmbDersFiltre_SelectedIndexChanged;
            // 
            // dgvTalepler
            // 
            dgvTalepler.BackgroundColor = Color.SeaShell;
            dgvTalepler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTalepler.Location = new Point(245, 183);
            dgvTalepler.Name = "dgvTalepler";
            dgvTalepler.RowHeadersWidth = 51;
            dgvTalepler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTalepler.Size = new Size(798, 439);
            dgvTalepler.TabIndex = 8;
            dgvTalepler.CellContentClick += dgvTalepler_CellContentClick;
            // 
            // btnYardimTeklifEt
            // 
            btnYardimTeklifEt.BackColor = Color.DarkRed;
            btnYardimTeklifEt.ForeColor = SystemColors.ControlLightLight;
            btnYardimTeklifEt.Location = new Point(289, 655);
            btnYardimTeklifEt.Name = "btnYardimTeklifEt";
            btnYardimTeklifEt.Size = new Size(212, 48);
            btnYardimTeklifEt.TabIndex = 9;
            btnYardimTeklifEt.Text = "Yardım Teklif Et";
            btnYardimTeklifEt.UseVisualStyleBackColor = false;
            btnYardimTeklifEt.Click += btnYardimTeklifEt_Click;
            // 
            // btnYardımıTamamla
            // 
            btnYardımıTamamla.BackColor = Color.DarkRed;
            btnYardımıTamamla.ForeColor = SystemColors.ControlLightLight;
            btnYardımıTamamla.Location = new Point(831, 655);
            btnYardımıTamamla.Name = "btnYardımıTamamla";
            btnYardımıTamamla.Size = new Size(212, 48);
            btnYardımıTamamla.TabIndex = 11;
            btnYardımıTamamla.Text = "Yardımı Tamamla (+20 puan)";
            btnYardımıTamamla.UseVisualStyleBackColor = false;
            btnYardımıTamamla.Click += btnYardımıTamamla_Click;
            // 
            // btnGeriDon
            // 
            btnGeriDon.Location = new Point(609, 739);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(98, 31);
            btnGeriDon.TabIndex = 14;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = true;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // FrmOgrenciPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.BlanchedAlmond;
            BackgroundImage = Properties.Resources.Untitled;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1127, 803);
            Controls.Add(btnGeriDon);
            Controls.Add(btnYardımıTamamla);
            Controls.Add(btnYardimTeklifEt);
            Controls.Add(dgvTalepler);
            Controls.Add(cmbDersFiltre);
            Controls.Add(label3);
            Controls.Add(btnRozetler);
            Controls.Add(btnCalismaGruplari);
            Controls.Add(btnYenitalep);
            Controls.Add(btnYardimAkisi);
            Controls.Add(label2);
            Controls.Add(label1);
            DoubleBuffered = true;
            Name = "FrmOgrenciPanel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StuBuddy - Öğrenci Paneli";
            Load += FrmOgrenciPanel_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTalepler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnYardimAkisi;
        private Button btnYenitalep;
        private Button btnCalismaGruplari;
        private Button btnRozetler;
        private Label label3;
        private ComboBox cmbDersFiltre;
        private DataGridView dgvTalepler;
        private Button btnYardimTeklifEt;
        private Button btnYardımıTamamla;
        private Button btnGeriDon;
    }
}