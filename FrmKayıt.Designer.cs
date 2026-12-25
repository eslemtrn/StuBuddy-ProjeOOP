namespace ProjeOOP
{
    partial class FrmKayıt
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
            txtOgrenciNo = new TextBox();
            label2 = new Label();
            txtAdSoyad = new TextBox();
            label3 = new Label();
            label4 = new Label();
            txtSifre = new TextBox();
            label5 = new Label();
            btnKayitTamamla = new Button();
            txtBolum = new TextBox();
            txtEposta = new TextBox();
            btnGeriDon = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Georgia", 10.2F);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(377, 338);
            label1.Name = "label1";
            label1.Size = new Size(80, 20);
            label1.TabIndex = 0;
            label1.Text = "Ad Soyad";
            // 
            // txtOgrenciNo
            // 
            txtOgrenciNo.Location = new Point(551, 388);
            txtOgrenciNo.Name = "txtOgrenciNo";
            txtOgrenciNo.Size = new Size(175, 27);
            txtOgrenciNo.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Georgia", 10.2F);
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(377, 388);
            label2.Name = "label2";
            label2.Size = new Size(95, 20);
            label2.TabIndex = 2;
            label2.Text = "Öğrenci No";
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(551, 335);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(175, 27);
            txtAdSoyad.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Georgia", 10.2F);
            label3.ForeColor = SystemColors.ControlText;
            label3.Location = new Point(377, 445);
            label3.Name = "label3";
            label3.Size = new Size(59, 20);
            label3.TabIndex = 4;
            label3.Text = "Bölüm";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Georgia", 10.2F);
            label4.ForeColor = SystemColors.ControlText;
            label4.Location = new Point(377, 496);
            label4.Name = "label4";
            label4.Size = new Size(67, 20);
            label4.TabIndex = 6;
            label4.Text = "E-Posta";
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(551, 550);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(175, 27);
            txtSifre.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Georgia", 10.2F);
            label5.ForeColor = SystemColors.ControlText;
            label5.Location = new Point(377, 550);
            label5.Name = "label5";
            label5.Size = new Size(45, 20);
            label5.TabIndex = 8;
            label5.Text = "Şifre";
            // 
            // btnKayitTamamla
            // 
            btnKayitTamamla.BackColor = Color.DarkRed;
            btnKayitTamamla.Font = new Font("Georgia", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnKayitTamamla.ForeColor = SystemColors.ControlLightLight;
            btnKayitTamamla.Location = new Point(479, 616);
            btnKayitTamamla.Name = "btnKayitTamamla";
            btnKayitTamamla.Size = new Size(140, 53);
            btnKayitTamamla.TabIndex = 10;
            btnKayitTamamla.Text = "Kayıt Ol";
            btnKayitTamamla.UseVisualStyleBackColor = false;
            btnKayitTamamla.Click += btnKayitTamamla_Click;
            // 
            // txtBolum
            // 
            txtBolum.Location = new Point(551, 445);
            txtBolum.Name = "txtBolum";
            txtBolum.Size = new Size(175, 27);
            txtBolum.TabIndex = 11;
            // 
            // txtEposta
            // 
            txtEposta.Location = new Point(551, 489);
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(175, 27);
            txtEposta.TabIndex = 12;
            // 
            // btnGeriDon
            // 
            btnGeriDon.Location = new Point(690, 658);
            btnGeriDon.Name = "btnGeriDon";
            btnGeriDon.Size = new Size(98, 31);
            btnGeriDon.TabIndex = 13;
            btnGeriDon.Text = "Geri Dön";
            btnGeriDon.UseVisualStyleBackColor = true;
            btnGeriDon.Click += btnGeriDon_Click;
            // 
            // FrmKayıt
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Group_1__1_;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1127, 803);
            Controls.Add(btnGeriDon);
            Controls.Add(txtEposta);
            Controls.Add(txtBolum);
            Controls.Add(btnKayitTamamla);
            Controls.Add(txtSifre);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(txtAdSoyad);
            Controls.Add(label3);
            Controls.Add(txtOgrenciNo);
            Controls.Add(label2);
            Controls.Add(label1);
            DoubleBuffered = true;
            Name = "FrmKayıt";
            Text = "FrmKayıt";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private TextBox txtOgrenciNo;
        private Label label2;
        private TextBox txtAdSoyad;
        private Label label3;
        private TextBox textBox4;
        private Label label4;
        private TextBox txtSifre;
        private Label label5;
        private Button btnKayitTamamla;
        private TextBox txtBolum;
        private TextBox txtEposta;
        private Button btnGeriDon;
    }
}