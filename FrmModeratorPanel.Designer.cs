namespace ProjeOOP
{
    partial class FrmModeratorPanel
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
            btnModTalepler = new Button();
            btnModKullanicilar = new Button();
            label3 = new Label();
            dgvModerator = new DataGridView();
            btnOnayla = new Button();
            btnSil = new Button();
            btnGeriDon = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvModerator).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe Print", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.AntiqueWhite;
            label1.Location = new Point(27, 108);
            label1.Name = "label1";
            label1.Size = new Size(160, 50);
            label1.TabIndex = 1;
            label1.Text = "StuBuddy";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe Print", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.AntiqueWhite;
            label2.Location = new Point(17, 172);
            label2.Name = "label2";
            label2.Size = new Size(170, 50);
            label2.TabIndex = 2;
            label2.Text = "Moderatör";
            // 
            // btnModTalepler
            // 
            btnModTalepler.Location = new Point(17, 256);
            btnModTalepler.Name = "btnModTalepler";
            btnModTalepler.Size = new Size(164, 37);
            btnModTalepler.TabIndex = 3;
            btnModTalepler.Text = "Yardım Talepleri";
            btnModTalepler.UseVisualStyleBackColor = true;
            btnModTalepler.Click += btnModTalepler_Click;
            // 
            // btnModKullanicilar
            // 
            btnModKullanicilar.Location = new Point(17, 317);
            btnModKullanicilar.Name = "btnModKullanicilar";
            btnModKullanicilar.Size = new Size(164, 37);
            btnModKullanicilar.TabIndex = 4;
            btnModKullanicilar.Text = "Kullanıcı Yönetimi";
            btnModKullanicilar.UseVisualStyleBackColor = true;
            btnModKullanicilar.Click += btnModKullanicilar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Lucida Fax", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(328, 55);
            label3.Name = "label3";
            label3.Size = new Size(638, 40);
            label3.TabIndex = 5;
            label3.Text = "Moderatör Onay ve Denetim Paneli";
            label3.Click += label3_Click;
            // 
            // dgvModerator
            // 
            dgvModerator.BackgroundColor = Color.Gainsboro;
            dgvModerator.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvModerator.Location = new Point(219, 134);
            dgvModerator.Name = "dgvModerator";
            dgvModerator.RowHeadersWidth = 51;
            dgvModerator.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvModerator.Size = new Size(896, 405);
            dgvModerator.TabIndex = 6;
            dgvModerator.CellContentClick += dgvModerator_CellContentClick;
            // 
            // btnOnayla
            // 
            btnOnayla.BackColor = Color.DarkRed;
            btnOnayla.ForeColor = SystemColors.ControlLightLight;
            btnOnayla.Location = new Point(825, 568);
            btnOnayla.Name = "btnOnayla";
            btnOnayla.Size = new Size(141, 55);
            btnOnayla.TabIndex = 7;
            btnOnayla.Text = "İlanı Onayla";
            btnOnayla.UseVisualStyleBackColor = false;
            btnOnayla.Click += btnOnayla_Click;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.DarkRed;
            btnSil.ForeColor = SystemColors.ControlLightLight;
            btnSil.Location = new Point(349, 568);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(158, 55);
            btnSil.TabIndex = 8;
            btnSil.Text = "İlanı Sil/ Reddet";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnGeriDon
            // 
            btnGeriDon.Location = new Point(608, 667);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(98, 31);
            btnGeriDon.TabIndex = 14;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = true;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // FrmModeratorPanel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Untitled;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1127, 803);
            Controls.Add(btnGeriDon);
            Controls.Add(btnSil);
            Controls.Add(btnOnayla);
            Controls.Add(dgvModerator);
            Controls.Add(label3);
            Controls.Add(btnModKullanicilar);
            Controls.Add(btnModTalepler);
            Controls.Add(label2);
            Controls.Add(label1);
            DoubleBuffered = true;
            Name = "FrmModeratorPanel";
            Text = "FrmModeratorPanel";
            Load += FrmModeratorPanel_Load;
            ((System.ComponentModel.ISupportInitialize)dgvModerator).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnModTalepler;
        private Button btnModKullanicilar;
        private Label label3;
        private DataGridView dgvModerator;
        private Button btnOnayla;
        private Button btnSil;
        private Button btnGeriDon;
    }
}