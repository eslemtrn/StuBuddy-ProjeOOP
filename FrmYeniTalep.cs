using System;
using System.Linq;
using System.Windows.Forms;
using ProjeOOP.StuBuddyLibrary;

namespace ProjeOOP
{
    public partial class FrmYeniTalep : Form
    {
        public FrmYeniTalep()
        {
            InitializeComponent();
            btnKaydet.Click += btnKaydet_Click;

        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(cmbDersAdi.Text) ||
                string.IsNullOrWhiteSpace(txtKonuBasligi.Text) ||
                string.IsNullOrWhiteSpace(txtAciklama.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int yeniId = VeriDeposu.Talepler.Any()
                ? VeriDeposu.Talepler.Max(t => t.TalepId) + 1
                : 101;

            var yeniTalep = new YardimTalebi
            {
                TalepId = yeniId,
                DersAdi = cmbDersAdi.Text.Trim(),
                KonuBasligi = txtKonuBasligi.Text.Trim(),
                Aciklama = txtAciklama.Text.Trim(),
                OlusturanOgrenci = VeriDeposu.AktifKullanici != null
                    ? VeriDeposu.AktifKullanici.AdSoyad
                    : "Bilinmeyen Öğrenci",
                Durum = "Onay Bekliyor"
            };

            VeriDeposu.Talepler.Add(yeniTalep);
            MessageBox.Show($"Yardım talebiniz (#{yeniId}) oluşturuldu! Moderatör onayı bekliyor.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void FrmYeniTalep_Load(object sender, EventArgs e) { }
    }
}