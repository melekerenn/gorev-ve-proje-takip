using System;
using System.Collections.Generic;
using GorevTakipKonsol.Modeller;

namespace GorevTakipKonsol.Veri
{
    public class UygulamaVerisi
    {
        public List<ProjeVerisi> Projeler { get; set; }
            = new List<ProjeVerisi>();

        public List<CalisanVerisi> Calisanlar { get; set; }
            = new List<CalisanVerisi>();

        public int SonProjeId { get; set; }

        public int SonCalisanId { get; set; }

        public int SonIsId { get; set; }
    }

    public class ProjeVerisi
    {
        public int Id { get; set; }

        public string Ad { get; set; } = "";

        public string Aciklama { get; set; } = "";

        public DateTime BaslangicTarihi { get; set; }

        public DateTime BitisTarihi { get; set; }

        public List<IsKalemiVerisi> IsKalemleri { get; set; }
            = new List<IsKalemiVerisi>();
    }

    public class CalisanVerisi
    {
        public int Id { get; set; }

        public string AdSoyad { get; set; } = "";

        public string Unvan { get; set; } = "";
    }

    public class IsKalemiVerisi
    {
        public int Id { get; set; }

        public string Tur { get; set; } = "";

        public string Baslik { get; set; } = "";

        public string Aciklama { get; set; } = "";

        public DateTime OlusturmaTarihi { get; set; }

        public IsDurumu Durum { get; set; }

        public int? AtananCalisanId { get; set; }

        public int Oncelik { get; set; }

        public bool KritikMi { get; set; }

        public string Konu { get; set; } = "";
    }
}