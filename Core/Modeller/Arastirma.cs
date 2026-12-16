using System;
using GorevTakipKonsol.Hatalar;

namespace GorevTakipKonsol.Modeller
{
    public class Arastirma : IsKalemi
    {
        private string _konu = "";

        public string Konu
        {
            get { return _konu; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new GecersizIslemException(
                        "Araştırma konusu boş olamaz.");
                }

                _konu = value.Trim();
            }
        }

        public Arastirma(
            string baslik,
            string aciklama,
            string konu,
            DateTime? olusturmaTarihi = null)
            : base(baslik, aciklama, olusturmaTarihi)
        {
            Konu = konu;
        }

        public override int TeslimSuresiGun()
        {
            return 14;
        }

        public override string ToString()
        {
            return base.ToString() +
                   $" | Araştırma Konusu: {Konu}";
        }
    }
}