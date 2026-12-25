using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ProjeOOP.StuBuddyLibrary;

namespace ProjeOOP
{
    public partial class FrmOgrenciPanel : Form
    {
        private bool gruplarGosteriliyor = false;

        public FrmOgrenciPanel()
        {
            InitializeComponent();
        }

        private void FrmOgrenciPanel_Load(object sender, EventArgs e)
        {
            cmbDersFiltre.Items.Clear();
            cmbDersFiltre.Items.Add("Tümü");
            cmbDersFiltre.Items.Add("Nesne Yönelimli Programlama");
            cmbDersFiltre.Items.Add("Veri Yapıları");
            cmbDersFiltre.Items.Add("Algoritmalar");
            cmbDersFiltre.Items.Add("Ayrık Matematik");
            cmbDersFiltre.Items.Add("Matematik");
            cmbDersFiltre.SelectedIndex = 0;

            dgvTalepler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTalepler.MultiSelect = false;

            // Tasarıma txtAra eklediysen anlık aramayı otomatik bağlar
            var araKutusu = this.Controls.Find("txtAra", true).FirstOrDefault() as TextBox;
            if (araKutusu != null)
            {
                araKutusu.TextChanged += (s, ev) => ListeYenile(araKutusu.Text);
            }

            PuanGuncelle();
            TalepleriListele("Tümü");
        }

        private void PuanGuncelle()
        {
            if (VeriDeposu.AktifKullanici is Ogrenci aktifOgr)
            {
                label2.Text = $"Yardımseverlik Puanı: {aktifOgr.YardimseverlikPuani} XP";
                this.Text = $"StuBuddy - Öğrenci Paneli | {aktifOgr.AdSoyad}";
            }
        }

        private void ListeYenile(string aramaMetni = "")
        {
            if (gruplarGosteriliyor)
                GruplariListele(aramaMetni);
            else
                TalepleriListele(cmbDersFiltre.SelectedItem?.ToString() ?? "Tümü", aramaMetni);
        }

        private void TalepleriListele(string filtre, string arama = "")
        {
            gruplarGosteriliyor = false;
            label1.Text = "Açık Yardım Talepleri";
            cmbDersFiltre.Visible = true;
            btnYardimTeklifEt.Text = "Yardım Teklif Et";
            btnYardımıTamamla.Visible = true;

            var liste = VeriDeposu.Talepler.AsEnumerable();
            if (!string.IsNullOrEmpty(filtre) && filtre != "Tümü")
            {
                liste = liste.Where(t => t.DersAdi == filtre);
            }
            if (!string.IsNullOrWhiteSpace(arama))
            {
                string q = arama.Trim().ToLower();
                liste = liste.Where(t =>
                    (t.DersAdi?.ToLower().Contains(q) ?? false) ||
                    (t.KonuBasligi?.ToLower().Contains(q) ?? false) ||
                    (t.OlusturanOgrenci?.ToLower().Contains(q) ?? false));
            }

            dgvTalepler.DataSource = null;
            dgvTalepler.DataSource = liste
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

        private void GruplariListele(string arama = "")
        {
            gruplarGosteriliyor = true;
            label1.Text = "Aktif Çalışma Grupları";
            cmbDersFiltre.Visible = false;
            btnYardimTeklifEt.Text = "Gruba Katıl";
            btnYardımıTamamla.Visible = false;

            var liste = VeriDeposu.Gruplar.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(arama))
            {
                string q = arama.Trim().ToLower();
                liste = liste.Where(g =>
                    (g.GrupAdi?.ToLower().Contains(q) ?? false) ||
                    (g.DersKategorisi?.ToLower().Contains(q) ?? false));
            }

            dgvTalepler.DataSource = null;
            dgvTalepler.DataSource = liste
                .Select(g => new
                {
                    ID = g.GrupId,
                    GrupAdı = g.GrupAdi,
                    Ders = g.DersKategorisi,
                    Kontenjan = g.Kontenjan,
                    ÜyeSayısı = g.Uyeler != null ? g.Uyeler.Count : 0
                })
                .ToList();
        }

        private void cmbDersFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!gruplarGosteriliyor)
            {
                TalepleriListele(cmbDersFiltre.SelectedItem?.ToString() ?? "Tümü");
            }
        }

        private void btnYardimAkisi_Click(object sender, EventArgs e)
        {
            TalepleriListele("Tümü");
        }

        private void btnYenitalep_Click(object sender, EventArgs e)
        {
            FrmYeniTalep yeniTalepFormu = new FrmYeniTalep();
            if (yeniTalepFormu.ShowDialog() == DialogResult.OK)
            {
                VeriDeposu.VerileriKaydet();
                TalepleriListele(cmbDersFiltre.SelectedItem?.ToString() ?? "Tümü");
            }
        }

        private void btnCalismaGruplari_Click(object sender, EventArgs e)
        {
            GruplariListele();
        }

        private void btnRozetler_Click(object sender, EventArgs e)
        {
            if (VeriDeposu.AktifKullanici is Ogrenci aktifOgr)
            {
                if (aktifOgr.Rozetler.Count == 0)
                {
                    MessageBox.Show("Henüz kazandığınız bir rozet yok. 40 XP'de 'İlk Yardımsever' rozetini kazanırsınız!", "Rozet ve Sertifika", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string rozetMetni = string.Join("\n", aktifOgr.Rozetler.Select(r => $"• {r.Ad}: {r.Aciklama}"));
                    MessageBox.Show($"Kazanılan Rozetleriniz:\n\n{rozetMetni}", "Rozet ve Sertifika", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnYardimTeklifEt_Click(object sender, EventArgs e)
        {
            if (dgvTalepler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen tablodan bir satır seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int seciliId = Convert.ToInt32(dgvTalepler.SelectedRows[0].Cells["ID"].Value);

            if (gruplarGosteriliyor)
            {
                var grup = VeriDeposu.Gruplar.FirstOrDefault(g => g.GrupId == seciliId);
                if (grup == null) return;

                if (grup.Uyeler == null) grup.Uyeler = new List<string>();
                string ad = VeriDeposu.AktifKullanici?.AdSoyad ?? "Öğrenci";

                if (grup.Uyeler.Contains(ad))
                {
                    MessageBox.Show("Bu çalışma grubuna zaten katıldınız.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (grup.Uyeler.Count >= grup.Kontenjan)
                {
                    MessageBox.Show("Bu grubun kontenjanı dolmuş.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                grup.Uyeler.Add(ad);
                VeriDeposu.VerileriKaydet();
                MessageBox.Show($"'{grup.GrupAdi}' grubuna başarıyla katıldınız!", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                GruplariListele();
                return;
            }

            YardimTalebi seciliTalep = VeriDeposu.Talepler.FirstOrDefault(t => t.TalepId == seciliId);
            if (seciliTalep != null)
            {
                if (seciliTalep.Durum == "Tamamlandı")
                {
                    MessageBox.Show("Bu talep zaten tamamlanmış.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                seciliTalep.Durum = "Yardım Ediliyor";
                VeriDeposu.VerileriKaydet();
                MessageBox.Show($"Talep #{seciliId} için yardım teklifiniz iletildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TalepleriListele(cmbDersFiltre.SelectedItem?.ToString() ?? "Tümü");
            }
        }

        private void btnYardımıTamamla_Click(object sender, EventArgs e)
        {
            if (gruplarGosteriliyor) return;

            if (dgvTalepler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen tablodan tamamladığınız yardım talebini seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int seciliId = Convert.ToInt32(dgvTalepler.SelectedRows[0].Cells["ID"].Value);
            YardimTalebi seciliTalep = VeriDeposu.Talepler.FirstOrDefault(t => t.TalepId == seciliId);

            if (seciliTalep != null)
            {
                if (seciliTalep.Durum == "Tamamlandı")
                {
                    MessageBox.Show("Bu talep zaten tamamlanmış; tekrar puan kazanılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                seciliTalep.Durum = "Tamamlandı";

                if (VeriDeposu.AktifKullanici is Ogrenci aktifOgr)
                {
                    int oncekiRozetSayisi = aktifOgr.Rozetler.Count;
                    aktifOgr.PuanEkle(20);
                    string ekMesaj = aktifOgr.Rozetler.Count > oncekiRozetSayisi
                        ? $"\n🎉 Yeni rozet kazandınız: {aktifOgr.Rozetler.Last().Ad}!"
                        : "";

                    MessageBox.Show($"Yardım tamamlandı! +20 XP kazandınız.\nYeni Puanınız: {aktifOgr.YardimseverlikPuani} XP{ekMesaj}", "Tebrikler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    PuanGuncelle();
                }

                VeriDeposu.VerileriKaydet();
                TalepleriListele(cmbDersFiltre.SelectedItem?.ToString() ?? "Tümü");
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void dgvTalepler_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            VeriDeposu.AktifKullanici = null;
            Form1 girisFormu = new Form1();
            girisFormu.Show();
            this.Close();
        }
    }
}