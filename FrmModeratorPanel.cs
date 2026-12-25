using System;
using System.Linq;
using System.Windows.Forms;
using ProjeOOP.StuBuddyLibrary;

namespace ProjeOOP
{
    public partial class FrmModeratorPanel : Form
    {
        private bool taleplerGosteriliyor = true;

        public FrmModeratorPanel()
        {
            InitializeComponent();
        }

        private void FrmModeratorPanel_Load(object sender, EventArgs e)
        {
            if (VeriDeposu.AktifKullanici is Moderator mod)
            {
                this.Text = $"StuBuddy - Moderatör Paneli | {mod.AdSoyad}";
            }

            dgvModerator.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvModerator.MultiSelect = false;

            TalepleriListele();
        }

        private void TalepleriListele()
        {
            taleplerGosteriliyor = true;
            dgvModerator.DataSource = null;
            dgvModerator.DataSource = VeriDeposu.Talepler
                .Select(t => new
                {
                    ID = t.TalepId,
                    Ders = t.DersAdi,
                    Konu = t.KonuBasligi,
                    Açıklama = t.Aciklama,
                    Öğrenci = t.OlusturanOgrenci,
                    Durum = t.Durum
                })
                .ToList();
        }

        private void KullanicilariListele()
        {
            taleplerGosteriliyor = false;
            dgvModerator.DataSource = null;
            dgvModerator.DataSource = VeriDeposu.Kullanicilar
                .Select(k => new
                {
                    ID = k.Id,
                    AdSoyad = k.AdSoyad,
                    Eposta = k.Eposta,
                    RolBilgisi = k.RolBilgisiGetir()
                })
                .ToList();
        }

        private void btnModTalepler_Click(object sender, EventArgs e)
        {
            TalepleriListele();
        }

        private void btnModKullanicilar_Click(object sender, EventArgs e)
        {
            KullanicilariListele();
        }

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            if (!taleplerGosteriliyor)
            {
                MessageBox.Show("Onaylama işlemi için önce 'Talepler' listesini açmalısınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvModerator.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen onaylamak istediğiniz yardım talebini seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int seciliId = Convert.ToInt32(dgvModerator.SelectedRows[0].Cells["ID"].Value);
            YardimTalebi seciliTalep = VeriDeposu.Talepler.FirstOrDefault(t => t.TalepId == seciliId);

            if (seciliTalep != null)
            {
                IOnaylanabilir onaylanabilir = seciliTalep;
                onaylanabilir.Onayla();

                MessageBox.Show($"Talep #{seciliId} onaylandı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TalepleriListele();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvModerator.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen işlem yapmak istediğiniz satırı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int seciliId = Convert.ToInt32(dgvModerator.SelectedRows[0].Cells["ID"].Value);

            if (taleplerGosteriliyor)
            {
                YardimTalebi seciliTalep = VeriDeposu.Talepler.FirstOrDefault(t => t.TalepId == seciliId);
                if (seciliTalep != null)
                {
                    DialogResult secim = MessageBox.Show(
                        "Bu talebi 'Reddedildi' olarak işaretlemek ister misiniz?\n\n• Evet: Talebi Reddet\n• Hayır: Talebi Tamamen Sil",
                        "Reddet veya Sil",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question);

                    if (secim == DialogResult.Yes)
                    {
                        IOnaylanabilir onaylanabilir = seciliTalep;
                        onaylanabilir.Reddet();
                        MessageBox.Show($"Talep #{seciliId} reddedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (secim == DialogResult.No)
                    {
                        VeriDeposu.Talepler.Remove(seciliTalep);
                        MessageBox.Show("Seçili talep silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    TalepleriListele();
                }
            }
            else
            {
                Kullanici seciliKullanici = VeriDeposu.Kullanicilar.FirstOrDefault(k => k.Id == seciliId);
                if (seciliKullanici != null)
                {
                    if (VeriDeposu.AktifKullanici != null && seciliKullanici.Id == VeriDeposu.AktifKullanici.Id)
                    {
                        MessageBox.Show("Kendi aktif moderatör hesabınızı silemezsiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    VeriDeposu.Kullanicilar.Remove(seciliKullanici);
                    MessageBox.Show("Seçili kullanıcı silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    KullanicilariListele();
                }
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void dgvModerator_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            VeriDeposu.AktifKullanici = null;
            Form1 girisFormu = new Form1();
            girisFormu.Show();
            this.Close();
        }
    }
}