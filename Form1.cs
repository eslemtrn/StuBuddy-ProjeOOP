using ProjeOOP.StuBuddyLibrary;
using ProjeOOP.StuBuddyLibrary;

using System;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ProjeOOP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            // Tasarımdaki şifre kutusunun adı textBox2 ise textBox2.Text yaz
            string eposta = txtEposta.Text.Trim();
            string sifre = textSifre.Text.Trim();

            if (string.IsNullOrEmpty(eposta) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen e-posta ve şifre alanlarını doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Kullanici bulunanKullanici = VeriDeposu.Kullanicilar
                .FirstOrDefault(k => k.Eposta == eposta && k.Sifre == sifre);

            if (bulunanKullanici == null)
            {
                MessageBox.Show("E-posta veya şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            VeriDeposu.AktifKullanici = bulunanKullanici;
            MessageBox.Show($"Hoş geldiniz!\n{bulunanKullanici.RolBilgisiGetir()}", "Giriş Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (bulunanKullanici is Ogrenci)
            {
                FrmOgrenciPanel ogrenciPanel = new FrmOgrenciPanel();
                ogrenciPanel.Show();
                this.Hide();
            }
            else if (bulunanKullanici is Moderator)
            {
                FrmModeratorPanel modPanel = new FrmModeratorPanel();
                modPanel.Show();
                this.Hide();
            }
        }

        // Tasarımdaki LinkLabel olayı
        private void lnkKayitOl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmKayıt kayitForm = new FrmKayıt();
            kayitForm.Show();
            this.Hide();
        }

        private void txtEposta_TextChanged(object sender, EventArgs e)
        {

        }
    }
}