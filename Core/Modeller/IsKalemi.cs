using System;
using System.Globalization;
using GorevTakipKonsol.Arayuzler;
using GorevTakipKonsol.Hatalar;

namespace GorevTakipKonsol.Modeller
{
    public abstract class IsKalemi : IAranabilir
    {
        private static int _sayac = 0;

        private int _id;
        private string _baslik = "";
        private string _aciklama = "";
        private readonly DateTime _olusturmaTarihi;
        private IsDurumu _durum;
        private Calisan? _atananCalisan;

        public int Id
        {
            get { return _id; }
        }

        internal static int SonId
        {
            get { return _sayac; }
        }

        public string Baslik
        {
            get { return _baslik; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException(
                        "Başlık boş olamaz.");
                }

                _baslik = value.Trim();
            }
        }

        public string Aciklama
        {
            get { return _aciklama; }
            set { _aciklama = value ?? ""; }
        }

        public DateTime OlusturmaTarihi
        {
            get { return _olusturmaTarihi; }
        }

        public IsDurumu Durum
        {
            get { return _durum; }
        }

        public Calisan? AtananCalisan
        {
            get { return _atananCalisan; }
        }

        public DateTime SonTarih
        {
            get
            {
                return OlusturmaTarihi.AddDays(
                    TeslimSuresiGun());
            }
        }

        protected IsKalemi(
            string baslik,
            string aciklama,
            DateTime? olusturmaTarihi = null)
        {
            Baslik = baslik;
            Aciklama = aciklama;

            _id = ++_sayac;

            _olusturmaTarihi =
                olusturmaTarihi ?? DateTime.Today;

            _durum = IsDurumu.Yapilacak;
            _atananCalisan = null;
        }

        internal void IdGeriYukle(int id)
        {
            if (id <= 0)
            {
                throw new GecersizIslemException(
                    "Geçersiz iş ID değeri.");
            }

            _id = id;
            SayaciGuncelle(id);
        }

        internal static void SayaciGuncelle(int id)
        {
            _sayac = Math.Max(_sayac, id);
        }

        public abstract int TeslimSuresiGun();

        public bool GeciktiMi()
        {
            return Durum != IsDurumu.Tamamlandi &&
                   DateTime.Today > SonTarih.Date;
        }

        internal void CalisanaAta(Calisan calisan)
        {
            _atananCalisan = calisan;
            _durum = IsDurumu.DevamEdiyor;
        }

        internal void IsiTamamla()
        {
            _durum = IsDurumu.Tamamlandi;
        }

        public virtual bool Eslesir(string metin)
        {
            var karsilastirma =
                CultureInfo.GetCultureInfo("tr-TR")
                    .CompareInfo;

            return karsilastirma.IndexOf(
                       Baslik, metin,
                       CompareOptions.IgnoreCase) >= 0
                   ||
                   karsilastirma.IndexOf(
                       Aciklama, metin,
                       CompareOptions.IgnoreCase) >= 0;
        }

        public override string ToString()
        {
            string calisan =
                AtananCalisan?.AdSoyad ?? "Atanmamış";

            string durum = Durum switch
            {
                IsDurumu.Yapilacak => "Yapılacak",
                IsDurumu.DevamEdiyor => "Devam Ediyor",
                IsDurumu.Tamamlandi => "Tamamlandı",
                _ => "Bilinmiyor"
            };

            return $"ID: {Id}" +
                   $" | Tür: {GetType().Name}" +
                   $" | Başlık: {Baslik}" +
                   $" | Açıklama: {Aciklama}" +
                   $" | Durum: {durum}" +
                   $" | Çalışan: {calisan}" +
                   $" | Son Tarih: {SonTarih:dd.MM.yyyy}" +
                   $" | Gecikme: {(GeciktiMi() ? "Var" : "Yok")}";
        }
    }
}