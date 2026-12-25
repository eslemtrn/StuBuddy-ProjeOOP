namespace ProjeOOP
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            rbOgrenci = new RadioButton();
            rbModerator = new RadioButton();
            label1 = new Label();
            txtEposta = new TextBox();
            label2 = new Label();
            textSifre = new TextBox();
            btnGirisYap = new Button();
            lnkKayitOl = new LinkLabel();
            SuspendLayout();
            // 
            // rbOgrenci
            // 
            rbOgrenci.AutoSize = true;
            rbOgrenci.BackColor = Color.Transparent;
            rbOgrenci.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            rbOgrenci.Location = new Point(401, 344);
            rbOgrenci.Name = "rbOgrenci";
            rbOgrenci.Size = new Size(91, 27);
            rbOgrenci.TabIndex = 0;
            rbOgrenci.TabStop = true;
            rbOgrenci.Text = "Öğrenci";
            rbOgrenci.UseVisualStyleBackColor = false;
            // 
            // rbModerator
            // 
            rbModerator.AutoSize = true;
            rbModerator.BackColor = Color.Transparent;
            rbModerator.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            rbModerator.ForeColor = Color.Black;
            rbModerator.Location = new Point(577, 344);
            rbModerator.Name = "rbModerator";
            rbModerator.Size = new Size(113, 27);
            rbModerator.TabIndex = 1;
            rbModerator.TabStop = true;
            rbModerator.Text = "Moderatör";
            rbModerator.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Georgia Pro", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(329, 409);
            label1.Name = "label1";
            label1.Size = new Size(140, 24);
            label1.TabIndex = 2;
            label1.Text = "E-posta Adresi";
            // 
            // txtEposta
            // 
            txtEposta.Location = new Point(489, 406);
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(280, 27);
            txtEposta.TabIndex = 3;
            txtEposta.TextChanged += txtEposta_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia Pro", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(329, 468);
            label2.Name = "label2";
            label2.Size = new Size(52, 24);
            label2.TabIndex = 5;
            label2.Text = "Şifre";
            // 
            // textSifre
            // 
            textSifre.Location = new Point(489, 465);
            textSifre.Name = "textSifre";
            textSifre.PasswordChar = '*';
            textSifre.Size = new Size(280, 27);
            textSifre.TabIndex = 6;
            // 
            // btnGirisYap
            // 
            btnGirisYap.BackColor = Color.DarkRed;
            btnGirisYap.ForeColor = SystemColors.ControlLightLight;
            btnGirisYap.Location = new Point(489, 527);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(200, 40);
            btnGirisYap.TabIndex = 7;
            btnGirisYap.Text = "Giriş Yap";
            btnGirisYap.UseVisualStyleBackColor = false;
            btnGirisYap.Click += btnGirisYap_Click;
            // 
            // lnkKayitOl
            // 
            lnkKayitOl.AutoSize = true;
            lnkKayitOl.BackColor = Color.Transparent;
            lnkKayitOl.Font = new Font("Georgia", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lnkKayitOl.LinkColor = Color.DarkRed;
            lnkKayitOl.Location = new Point(476, 604);
            lnkKayitOl.Name = "lnkKayitOl";
            lnkKayitOl.Size = new Size(160, 20);
            lnkKayitOl.TabIndex = 8;
            lnkKayitOl.TabStop = true;
            lnkKayitOl.Text = "Yeni Hesap Oluştur ";
            lnkKayitOl.VisitedLinkColor = Color.FromArgb(255, 128, 128);
            lnkKayitOl.LinkClicked += lnkKayitOl_LinkClicked;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1127, 803);
            Controls.Add(lnkKayitOl);
            Controls.Add(btnGirisYap);
            Controls.Add(textSifre);
            Controls.Add(label2);
            Controls.Add(txtEposta);
            Controls.Add(label1);
            Controls.Add(rbModerator);
            Controls.Add(rbOgrenci);
            DoubleBuffered = true;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rbOgrenci;
        private RadioButton rbModerator;
        private Label label1;
        private TextBox txtEposta;
        private Label label2;
        private TextBox textSifre;
        private Button btnGirisYap;
        private LinkLabel lnkKayitOl;
    }
}
