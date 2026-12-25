using System;
using System.Collections.Generic;

namespace ProjeOOP.StuBuddyLibrary
{
    
    public abstract class Kullanici
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; }
        public string Eposta { get; set; }

        private string _sifre;
        public string Sifre
        {
            get => _sifre;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 4)
                    throw new ArgumentException("Şifre en az 4 karakter olmalıdır.");
                _sifre = value;
            }
        }

        public abstract string RolBilgisiGetir();
    }

    
    public class Ogrenci : Kullanici, IPuanlanabilir
    {
        public string OgrenciNo { get; set; }
        public string Bolum { get; set; }
        public int YardimseverlikPuani { get; private set; }
        public List<Rozet> Rozetler { get; set; } = new List<Rozet>();

        public Ogrenci()
        {
            YardimseverlikPuani = 0;
        }

        public void PuanEkle(int puan)
        {
            if (puan > 0)
            {
                YardimseverlikPuani += puan;
                RozetKontrolEt();
            }
        }

        private void RozetKontrolEt()
        {
            if (YardimseverlikPuani >= 20 && !Rozetler.Exists(r => r.Ad == "İlk Yardım Eli"))
                Rozetler.Add(new Rozet("İlk Yardım Eli", "İlk akademik yardımını tamamladın!", 20));

            if (YardimseverlikPuani >= 100 && !Rozetler.Exists(r => r.Ad == "Kampüs Mentoru"))
                Rozetler.Add(new Rozet("Kampüs Mentoru", "100 XP yardımseverlik puanına ulaştın!", 100));
        }

        public override string RolBilgisiGetir()
        {
            return $"Öğrenci | {Bolum} ({OgrenciNo}) - {YardimseverlikPuani} XP";
        }
    }

     
    public class Moderator : Kullanici
    {
        public string YetkiSeviyesi { get; set; } = "Tam Yetkili Moderatör";

        public void TalebiOnayla(YardimTalebi talep)
        {
            talep.Durum = "Onaylandı";
        }

        public void TalebiReddet(YardimTalebi talep)
        {
            talep.Durum = "Reddedildi";
        }

        public override string RolBilgisiGetir()
        {
            return $"Moderatör | {YetkiSeviyesi}";
        }
    }

    

    public class YardimTalebi : IOnaylanabilir
    {
        public int TalepId { get; set; }
        public string DersAdi { get; set; }
        public string KonuBasligi { get; set; }
        public string Aciklama { get; set; }
        public string OlusturanOgrenci { get; set; }
        public string Durum { get; set; } = "Onay Bekliyor";
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        
        public void Onayla()
        {
            Durum = "Onaylandı";
        }

        public void Reddet()
        {
            Durum = "Reddedildi";
        }
    }
    

    // 5. Çalışma Grubu Sınıfı 
    public class CalismaGrubu
    {
        public int GrupId { get; set; }
        public string GrupAdi { get; set; }
        public string DersKategorisi { get; set; }
        public int Kontenjan { get; set; }
        public List<string> Uyeler { get; set; } = new List<string>();
    }

    // 6. Rozet Sınıfı
    public class Rozet
    {
        public string Ad { get; set; }
        public string Aciklama { get; set; }
        public int GerekenPuan { get; set; }

        public Rozet(string ad, string aciklama, int gerekenPuan)
        {
            Ad = ad;
            Aciklama = aciklama;
            GerekenPuan = gerekenPuan;
        }
    }
}