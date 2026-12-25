using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ProjeOOP.StuBuddyLibrary
{
    public static class VeriDeposu
    {
        public static List<Kullanici> Kullanicilar { get; set; } = new List<Kullanici>();
        public static List<YardimTalebi> Talepler { get; set; } = new List<YardimTalebi>();
        public static List<CalismaGrubu> Gruplar { get; set; } = new List<CalismaGrubu>();
        public static Kullanici AktifKullanici { get; set; }

        private static readonly string DosyaYolu = "stubuddy_veriler.json";

        static VeriDeposu()
        {
            // Örnek Öğrenci
            var ogr = new Ogrenci
            {
                Id = 1,
                AdSoyad = "Eslem",
                OgrenciNo = "230709001",
                Bolum = "Bilişim Sistemleri Müh.",
                Eposta = "eslem@stu.edu.tr",
                Sifre = "1234"
            };
            ogr.PuanEkle(40);
            Kullanicilar.Add(ogr);

            // Örnek Moderatör
            var mod = new Moderator
            {
                Id = 2,
                AdSoyad = "Admin Moderatör",
                Eposta = "admin@stu.edu.tr",
                Sifre = "1234"
            };
            Kullanicilar.Add(mod);

            // Örnek Yardım Talepleri
            Talepler.Add(new YardimTalebi
            {
                TalepId = 101,
                DersAdi = "Nesne Yönelimli Programlama",
                KonuBasligi = "C# Kalıtım ve Polymorphism",
                Aciklama = "Abstract class ile interface farkını örnek üzerinde anlatabilecek var mı?",
                OlusturanOgrenci = "Zeynep Kaya",
                Durum = "Onaylandı"
            });

            Talepler.Add(new YardimTalebi
            {
                TalepId = 102,
                DersAdi = "Veri Yapıları",
                KonuBasligi = "Bağlı Listeler (Linked List)",
                Aciklama = "Çift yönlü bağlı listede araya eleman ekleme mantığında takıldım.",
                OlusturanOgrenci = "Mert Demir",
                Durum = "Onay Bekliyor"
            });

            // Örnek Çalışma Grupları
            Gruplar.Add(new CalismaGrubu
            {
                GrupId = 201,
                GrupAdi = "C# OOP Çalışma Ekibi",
                DersKategorisi = "Nesne Yönelimli Programlama",
                Kontenjan = 5,
                Uyeler = new List<string> { "Eslem", "Zeynep Kaya" }
            });

            Gruplar.Add(new CalismaGrubu
            {
                GrupId = 202,
                GrupAdi = "Veri Yapıları Final Grubu",
                DersKategorisi = "Veri Yapıları",
                Kontenjan = 4,
                Uyeler = new List<string> { "Mert Demir" }
            });
        }

        public static void VerileriKaydet()
        {
            try
            {
                var paket = new
                {
                    Ogrenciler = Kullanicilar.OfType<Ogrenci>().ToList(),
                    Moderatorler = Kullanicilar.OfType<Moderator>().ToList(),
                    Talepler = Talepler,
                    Gruplar = Gruplar
                };
                string json = JsonSerializer.Serialize(paket, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(DosyaYolu, json);
            }
            catch
            {
                // Dosya yazma hatasında uygulamayı kırma
            }
        }

        public static void VerileriYukle()
        {
            try
            {
                if (!File.Exists(DosyaYolu)) return;

                string json = File.ReadAllText(DosyaYolu);
                using var doc = JsonDocument.Parse(json);

                var yuklenenKullanicilar = new List<Kullanici>();

                if (doc.RootElement.TryGetProperty("Ogrenciler", out var ogrJson))
                {
                    var ogrenciler = JsonSerializer.Deserialize<List<Ogrenci>>(ogrJson.GetRawText());
                    if (ogrenciler != null) yuklenenKullanicilar.AddRange(ogrenciler);
                }

                if (doc.RootElement.TryGetProperty("Moderatorler", out var modJson))
                {
                    var modlar = JsonSerializer.Deserialize<List<Moderator>>(modJson.GetRawText());
                    if (modlar != null) yuklenenKullanicilar.AddRange(modlar);
                }

                if (yuklenenKullanicilar.Count > 0)
                    Kullanicilar = yuklenenKullanicilar;

                if (doc.RootElement.TryGetProperty("Talepler", out var taleplerJson))
                {
                    var yuklenenTalepler = JsonSerializer.Deserialize<List<YardimTalebi>>(taleplerJson.GetRawText());
                    if (yuklenenTalepler != null && yuklenenTalepler.Count > 0)
                        Talepler = yuklenenTalepler;
                }

                if (doc.RootElement.TryGetProperty("Gruplar", out var gruplarJson))
                {
                    var yuklenenGruplar = JsonSerializer.Deserialize<List<CalismaGrubu>>(gruplarJson.GetRawText());
                    if (yuklenenGruplar != null && yuklenenGruplar.Count > 0)
                        Gruplar = yuklenenGruplar;
                }
            }
            catch
            {
                // Bozuk JSON varsa varsayılan verilerle devam et
            }
        }
    }
}