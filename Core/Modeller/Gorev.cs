using System;
using GorevTakipKonsol.Hatalar;

namespace GorevTakipKonsol.Modeller
{
    public class Gorev : IsKalemi
    {
        private int _oncelik;

        public int Oncelik
        {
            get { return _oncelik; }
            set
            {
                if (value < 1 || value > 3)
                {
                    throw new GecersizIslemException(
                        "Öncelik 1, 2 veya 3 olmalıdır.");
                }

                _oncelik = value;
            }
        }

        public Gorev(
            string baslik,
            string aciklama,
            int oncelik,
            DateTime? olusturmaTarihi = null)
            : base(baslik, aciklama, olusturmaTarihi)
        {
            Oncelik = oncelik;
        }

        public override int TeslimSuresiGun()
        {
            if (Oncelik == 3)
            {
                return 3;
            }
            else if (Oncelik == 2)
            {
                return 7;
            }
            else
            {
                return 14;
            }
        }

        public override string ToString()
        {
            string oncelikAdi;

            if (Oncelik == 3)
            {
                oncelikAdi = "Yüksek";
            }
            else if (Oncelik == 2)
            {
                oncelikAdi = "Orta";
            }
            else
            {
                oncelikAdi = "Düşük";
            }

            return base.ToString() +
                   $" | Öncelik: {oncelikAdi}";
        }
    }
}