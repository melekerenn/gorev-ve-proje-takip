using System;
using System.Collections.Generic;
using System.Linq;
using GorevTakipKonsol.Modeller;
using GorevTakipKonsol.Arayuzler;
using GorevTakipKonsol.Hatalar;

namespace GorevTakipKonsol.Servisler
{
    public class Proje
    {
        private static int _sayac = 0;

        private int _id;
        private string _ad = "";
        private string _aciklama = "";
        private DateTime _baslangicTarihi;
        private DateTime _bitisTarihi;

        private readonly List<Calisan> _calisanlar =
            new List<Calisan>();

        private readonly List<IsKalemi> _isKalemleri =
            new List<IsKalemi>();

        public int Id
        {
            get { return _id; }
        }

        internal static int SonId
        {
            get { return _sayac; }
        }

        public string Ad
        {
            get { return _ad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException(
                        "Proje adı boş olamaz.");
                }

                _ad = value.Trim();
            }
        }

        public string Aciklama
        {
            get { return _aciklama; }
            set { _aciklama = value ?? ""; }
        }

        public DateTime BaslangicTarihi
        {
            get { return _baslangicTarihi; }
        }

        public DateTime BitisTarihi
        {
            get { return _bitisTarihi; }
        }

        public IReadOnlyList<Calisan> Calisanlar
        {
            get { return _calisanlar.AsReadOnly(); }
        }

        public IReadOnlyList<IsKalemi> IsKalemleri
        {
            get { return _isKalemleri.AsReadOnly(); }
        }

        public Proje(
            string ad,
            string aciklama = "",
            DateTime? baslangicTarihi = null,
            DateTime? bitisTarihi = null)
        {
            DateTime baslangic =
                baslangicTarihi ?? DateTime.Today;

            DateTime bitis =
                bitisTarihi ?? baslangic.AddDays(30);

            BilgileriGuncelle(
                ad, aciklama, baslangic, bitis);

            _id = ++_sayac;
        }

        internal void IdGeriYukle(int id)
        {
            if (id <= 0)
            {
                throw new GecersizIslemException(
                    "Geçersiz proje ID değeri.");
            }

            _id = id;
            SayaciGuncelle(id);
        }

        internal static void SayaciGuncelle(int id)
        {
            _sayac = Math.Max(_sayac, id);
        }

        public void BilgileriGuncelle(
            string ad,
            string aciklama,
            DateTime baslangicTarihi,
            DateTime bitisTarihi)
        {
            if (string.IsNullOrWhiteSpace(ad))
            {
                throw new GecersizIslemException(
                    "Proje adı boş olamaz.");
            }

            if (bitisTarihi.Date < baslangicTarihi.Date)
            {
                throw new GecersizIslemException(
                    "Bitiş tarihi başlangıç tarihinden önce olamaz.");
            }

            Ad = ad;
            Aciklama = aciklama;

            _baslangicTarihi = baslangicTarihi.Date;
            _bitisTarihi = bitisTarihi.Date;
        }

        public void CalisanEkle(Calisan calisan)
        {
            if (_calisanlar.Any(c => c.Id == calisan.Id))
            {
                throw new GecersizIslemException(
                    "Bu çalışan zaten kayıtlı.");
            }

            _calisanlar.Add(calisan);
        }

        public void IsKalemiEkle(IsKalemi isKalemi)
        {
            if (_isKalemleri.Any(i => i.Id == isKalemi.Id))
            {
                throw new GecersizIslemException(
                    "Bu iş kalemi zaten kayıtlı.");
            }

            _isKalemleri.Add(isKalemi);
        }


        public void IsKalemiDuzenle(
            int isId,
            string baslik,
            string aciklama,
            int oncelik,
            bool kritikMi,
            string konu)
        {
            IsKalemi isKalemi =
                _isKalemleri.Find(i => i.Id == isId)
                ?? throw new GecersizIslemException(
                    "İş kalemi bulunamadı.");

            if (string.IsNullOrWhiteSpace(baslik))
            {
                throw new GecersizIslemException(
                    "Başlık boş olamaz.");
            }

            if (isKalemi is Gorev gorev)
            {
                gorev.Oncelik = oncelik;
            }
            else if (isKalemi is HataKaydi hata)
            {
                hata.KritikMi = kritikMi;
            }
            else if (isKalemi is Arastirma arastirma)
            {
                arastirma.Konu = konu;
            }

            isKalemi.Baslik = baslik;
            isKalemi.Aciklama = aciklama;
        }

        public void IsKalemiSil(int isId)
        {
            IsKalemi isKalemi =
                _isKalemleri.Find(i => i.Id == isId)
                ?? throw new GecersizIslemException(
                    "İş kalemi bulunamadı.");

            if (isKalemi.AtananCalisan != null)
            {
                isKalemi.AtananCalisan.IsCikar(isKalemi);
            }

            _isKalemleri.Remove(isKalemi);
        }

        public List<IAranabilir> Ara(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                throw new GecersizIslemException(
                    "Arama metni boş olamaz.");
            }

            metin = metin.Trim();

            List<IAranabilir> sonuclar =
                new List<IAranabilir>();

            foreach (Calisan calisan in _calisanlar)
            {
                if (calisan.Eslesir(metin))
                {
                    sonuclar.Add(calisan);
                }
            }

            foreach (IsKalemi isKalemi in _isKalemleri)
            {
                if (isKalemi.Eslesir(metin))
                {
                    sonuclar.Add(isKalemi);
                }
            }

            return sonuclar;
        }

        public void Ata(int isId, int calisanId)
        {
            IsKalemi? isKalemi =
                _isKalemleri.Find(i => i.Id == isId);

            Calisan? calisan =
                _calisanlar.Find(c => c.Id == calisanId);

            if (isKalemi == null)
            {
                throw new GecersizIslemException(
                    "Girilen ID'ye ait iş bulunamadı.");
            }

            if (calisan == null)
            {
                throw new GecersizIslemException(
                    "Girilen ID'ye ait çalışan bulunamadı.");
            }

            if (isKalemi.Durum == IsDurumu.Tamamlandi)
            {
                throw new GecersizIslemException(
                    "Tamamlanmış bir iş yeniden atanamaz.");
            }

            if (isKalemi.AtananCalisan == calisan)
            {
                return;
            }

            if (calisan.AktifIsSayisi() >= 5)
            {
                throw new GecersizIslemException(
                    "Bir çalışanın en fazla 5 aktif işi olabilir.");
            }

            if (isKalemi.AtananCalisan != null)
            {
                isKalemi.AtananCalisan.IsCikar(isKalemi);
            }

            isKalemi.CalisanaAta(calisan);

            calisan.IsEkle(isKalemi);
        }

        public void Tamamla(int isId)
        {
            IsKalemi? isKalemi =
                _isKalemleri.Find(i => i.Id == isId);

            if (isKalemi == null)
            {
                throw new GecersizIslemException(
                    "İş kalemi bulunamadı.");
            }

            if (isKalemi.AtananCalisan == null)
            {
                throw new GecersizIslemException(
                    "Atanmamış bir iş tamamlanamaz.");
            }

            if (isKalemi.Durum == IsDurumu.Tamamlandi)
            {
                throw new GecersizIslemException(
                    "Bu iş zaten tamamlanmış.");
            }

            isKalemi.IsiTamamla();
        }

        public List<IsKalemi> GecikenleriGetir()
        {
            return _isKalemleri
                .Where(i => i.GeciktiMi())
                .OrderBy(i => i.SonTarih)
                .ToList();
        }

        public int TamamlananIsSayisi()
        {
            return _isKalemleri.Count(
                i => i.Durum == IsDurumu.Tamamlandi);
        }

        public double IlerlemeYuzdesi()
        {
            if (_isKalemleri.Count == 0)
            {
                return 0;
            }

            return Math.Round(
                TamamlananIsSayisi() * 100.0 /
                _isKalemleri.Count, 1);
        }

        public static Proje OrnekProjeOlustur()
        {
            Proje proje = new Proje(
                "Yazılım Geliştirme Projesi",
                "Web uygulamasının geliştirilmesi",
                DateTime.Today.AddDays(-10),
                DateTime.Today.AddDays(30));

            Calisan calisan1 =
                new Calisan("Ayşe Yılmaz",
                    "Yazılım Geliştirici");

            Calisan calisan2 =
                new Calisan("Mehmet Kaya",
                    "Test Uzmanı");

            Calisan calisan3 =
                new Calisan("Zeynep Demir",
                    "Araştırmacı");

            proje.CalisanEkle(calisan1);
            proje.CalisanEkle(calisan2);
            proje.CalisanEkle(calisan3);

            Gorev gorev1 = new Gorev(
                "Ana sayfa tasarımı",
                "Kullanıcı arayüzünün hazırlanması",
                3,
                DateTime.Today.AddDays(-5));

            Gorev gorev2 = new Gorev(
                "Veritabanı tasarımı",
                "Veri modelinin hazırlanması",
                2);

            HataKaydi hata1 = new HataKaydi(
                "Giriş ekranı hatası",
                "Giriş butonu çalışmıyor",
                true,
                DateTime.Today.AddDays(-3));

            Arastirma arastirma1 = new Arastirma(
                "Güvenlik araştırması",
                "Uygulama güvenliğinin incelenmesi",
                "Siber güvenlik");

            Gorev gorev3 = new Gorev(
                "Proje planı",
                "Proje aşamalarının belirlenmesi",
                1);

            proje.IsKalemiEkle(gorev1);
            proje.IsKalemiEkle(gorev2);
            proje.IsKalemiEkle(hata1);
            proje.IsKalemiEkle(arastirma1);
            proje.IsKalemiEkle(gorev3);

            proje.Ata(gorev1.Id, calisan1.Id);
            proje.Ata(hata1.Id, calisan2.Id);
            proje.Ata(arastirma1.Id, calisan3.Id);

            proje.Ata(gorev3.Id, calisan1.Id);
            proje.Tamamla(gorev3.Id);

            return proje;
        }
    }
}