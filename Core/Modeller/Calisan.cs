using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GorevTakipKonsol.Arayuzler;
using GorevTakipKonsol.Hatalar;

namespace GorevTakipKonsol.Modeller
{
    public class Calisan : IAranabilir
    {
        private static int _sayac = 0;

        private int _id;
        private string _adSoyad = "";
        private string _unvan = "";

        private readonly List<IsKalemi> _isler =
            new List<IsKalemi>();

        public int Id
        {
            get { return _id; }
        }

        internal static int SonId
        {
            get { return _sayac; }
        }

        public string AdSoyad
        {
            get { return _adSoyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException(
                        "Çalışanın adı boş olamaz.");
                }

                _adSoyad = value.Trim();
            }
        }

        public string Unvan
        {
            get { return _unvan; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException(
                        "Unvan boş olamaz.");
                }

                _unvan = value.Trim();
            }
        }

        public IReadOnlyList<IsKalemi> Isler
        {
            get { return _isler.AsReadOnly(); }
        }

        public Calisan(string adSoyad, string unvan)
        {
            AdSoyad = adSoyad;
            Unvan = unvan;

            _id = ++_sayac;
        }

        internal void IdGeriYukle(int id)
        {
            if (id <= 0)
            {
                throw new GecersizIslemException(
                    "Geçersiz çalışan ID değeri.");
            }

            _id = id;
            SayaciGuncelle(id);
        }

        internal static void SayaciGuncelle(int id)
        {
            _sayac = Math.Max(_sayac, id);
        }

        internal void IsEkle(IsKalemi isKalemi)
        {
            if (!_isler.Contains(isKalemi))
            {
                _isler.Add(isKalemi);
            }
        }

        internal void IsCikar(IsKalemi isKalemi)
        {
            _isler.Remove(isKalemi);
        }

        public int AktifIsSayisi()
        {
            return _isler.Count(
                i => i.Durum != IsDurumu.Tamamlandi);
        }

        public bool Eslesir(string metin)
        {
            var karsilastirma =
                CultureInfo.GetCultureInfo("tr-TR")
                    .CompareInfo;

            return karsilastirma.IndexOf(
                       AdSoyad, metin,
                       CompareOptions.IgnoreCase) >= 0
                   ||
                   karsilastirma.IndexOf(
                       Unvan, metin,
                       CompareOptions.IgnoreCase) >= 0;
        }

        public override string ToString()
        {
            return $"ID: {Id}" +
                   $" | Ad Soyad: {AdSoyad}" +
                   $" | Unvan: {Unvan}" +
                   $" | Aktif İş: {AktifIsSayisi()}/5" +
                   $" | Toplam İş: {_isler.Count}";
        }
    }
}