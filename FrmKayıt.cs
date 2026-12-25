using System;
using System.Linq;
using System.Windows.Forms;
using ProjeOOP.StuBuddyLibrary;

namespace ProjeOOP
{
    public partial class FrmKayıt : Form
    {
        public FrmKayıt()
        {
            InitializeComponent();
        }


       

        // Varsa Geri Dön / Giriş Yap Butonu veya Linki
        private void btnGeri_Click(object sender, EventArgs e)
        {
            Form1 girisForm = new Form1();
            girisForm.Show();
            this.Close();
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            Form1 girisFormu = new Form1();
            girisFormu.Show();
            this.Close();
        }

        private void btnKayitTamamla_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) ||
        string.IsNullOrWhiteSpace(txtOgrenciNo.Text) ||
        string.IsNullOrWhiteSpace(txtBolum.Text) ||
        string.IsNullOrWhiteSpace(txtEposta.Text) ||
        string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Aynı e-posta ile ikinci kez kayıt olunmasını engelle
                string girilenEposta = txtEposta.Text.Trim().ToLower();
                if (VeriDeposu.Kullanicilar.Any(k => k.Eposta.ToLower() == girilenEposta))
                {
                    MessageBox.Show("Bu e-posta adresi ile zaten kayıtlı bir kullanıcı var!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var yeniOgrenci = new Ogrenci
                {
                    Id = VeriDeposu.Kullanicilar.Count + 1,
                    AdSoyad = txtAdSoyad.Text.Trim(),
                    OgrenciNo = txtOgrenciNo.Text.Trim(),
                    Bolum = txtBolum.Text.Trim(),
                    Eposta = txtEposta.Text.Trim(),
                    Sifre = txtSifre.Text
                };

                VeriDeposu.Kullanicilar.Add(yeniOgrenci);
                VeriDeposu.VerileriKaydet();
                MessageBox.Show("Kayıt başarılı! Giriş ekranına yönlendiriliyorsunuz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Form1 girisFormu = new Form1();
                girisFormu.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}