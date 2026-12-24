using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using GorevTakipKonsol.Modeller;
using GorevTakipKonsol.Hatalar;
using GorevTakipKonsol.Veri;

namespace GorevTakipKonsol.Servisler
{
    public class ProjeYonetimi
    {
        private readonly List<Proje> _projeler =
            new List<Proje>();

        private readonly List<Calisan> _calisanlar =
            new List<Calisan>();

        private readonly JsonVeriServisi? _veriServisi;

        public IReadOnlyList<Proje> Projeler
        {
            get { return _projeler.AsReadOnly(); }
        }

        public IReadOnlyList<Calisan> Calisanlar
        {
            get { return _calisanlar.AsReadOnly(); }
        }

        public ProjeYonetimi() : this(null)
        {
        }

        public ProjeYonetimi(string? dosyaYolu)
        {
            if (!string.IsNullOrWhiteSpace(dosyaYolu))
            {
                _veriServisi =
                    new JsonVeriServisi(dosyaYolu);

                UygulamaVerisi? veri =
                    _veriServisi.Yukle();

                if (veri != null)
                {
                    VerileriGeriYukle(veri);
                    return;
                }
            }

            Proje ornekProje =
                Proje.OrnekProjeOlustur();

            _projeler.Add(ornekProje);

            foreach (Calisan calisan in ornekProje.Calisanlar)
            {
                _calisanlar.Add(calisan);
            }

            Kaydet();
        }

        public void Kaydet()
        {
            if (_veriServisi == null)
            {
                return;
            }

            UygulamaVerisi veri =
                new UygulamaVerisi();

            veri.SonProjeId = Proje.SonId;
            veri.SonCalisanId = Calisan.SonId;
            veri.SonIsId = IsKalemi.SonId;

            foreach (Calisan calisan in _calisanlar)
            {
                veri.Calisanlar.Add(
                    new CalisanVerisi
                    {
                        Id = calisan.Id,
                        AdSoyad = calisan.AdSoyad,
                        Unvan = calisan.Unvan
                    });
            }

            foreach (Proje proje in _projeler)
            {
                ProjeVerisi projeVerisi =
                    new ProjeVerisi
                    {
                        Id = proje.Id,
                        Ad = proje.Ad,
                        Aciklama = proje.Aciklama,
                        BaslangicTarihi =
                            proje.BaslangicTarihi,
                        BitisTarihi =
                            proje.BitisTarihi
                    };

                foreach (IsKalemi isKalemi in proje.IsKalemleri)
                {
                    IsKalemiVerisi isVerisi =
                        new IsKalemiVerisi
                        {
                            Id = isKalemi.Id,
                            Tur = isKalemi.GetType().Name,
                            Baslik = isKalemi.Baslik,
                            Aciklama = isKalemi.Aciklama,
                            OlusturmaTarihi =
                                isKalemi.OlusturmaTarihi,
                            Durum = isKalemi.Durum,
                            AtananCalisanId =
                                isKalemi.AtananCalisan?.Id
                        };

                    if (isKalemi is Gorev gorev)
                    {
                        isVerisi.Oncelik = gorev.Oncelik;
                    }
                    else if (isKalemi is HataKaydi hata)
                    {
                        isVerisi.KritikMi = hata.KritikMi;
                    }
                    else if (isKalemi is Arastirma arastirma)
                    {
                        isVerisi.Konu = arastirma.Konu;
                    }

                    projeVerisi.IsKalemleri.Add(isVerisi);
                }

                veri.Projeler.Add(projeVerisi);
            }

            _veriServisi.Kaydet(veri);
        }

        private void VerileriGeriYukle(
            UygulamaVerisi veri)
        {
            HashSet<int> calisanIdleri =
                new HashSet<int>();

            HashSet<int> projeIdleri =
                new HashSet<int>();

            HashSet<int> isIdleri =
                new HashSet<int>();

            foreach (CalisanVerisi kayit in veri.Calisanlar)
            {
                if (!calisanIdleri.Add(kayit.Id))
                {
                    throw new InvalidDataException(
                        "Tekrarlanan çalışan ID değeri.");
                }

                Calisan calisan =
                    new Calisan(
                        kayit.AdSoyad,
                        kayit.Unvan);

                calisan.IdGeriYukle(kayit.Id);

                _calisanlar.Add(calisan);
            }

            foreach (ProjeVerisi kayit in veri.Projeler)
            {
                if (!projeIdleri.Add(kayit.Id))
                {
                    throw new InvalidDataException(
                        "Tekrarlanan proje ID değeri.");
                }

                Proje proje = new Proje(
                    kayit.Ad,
                    kayit.Aciklama,
                    kayit.BaslangicTarihi,
                    kayit.BitisTarihi);

                proje.IdGeriYukle(kayit.Id);

                foreach (Calisan calisan in _calisanlar)
                {
                    proje.CalisanEkle(calisan);
                }

                foreach (IsKalemiVerisi isVerisi in kayit.IsKalemleri)
                {
                    if (!isIdleri.Add(isVerisi.Id))
                    {
                        throw new InvalidDataException(
                            "Tekrarlanan iş ID değeri.");
                    }

                    IsKalemi isKalemi;

                    switch (isVerisi.Tur)
                    {
                        case "Gorev":

                            isKalemi = new Gorev(
                                isVerisi.Baslik,
                                isVerisi.Aciklama,
                                isVerisi.Oncelik,
                                isVerisi.OlusturmaTarihi);

                            break;

                        case "HataKaydi":

                            isKalemi = new HataKaydi(
                                isVerisi.Baslik,
                                isVerisi.Aciklama,
                                isVerisi.KritikMi,
                                isVerisi.OlusturmaTarihi);

                            break;

                        case "Arastirma":

                            isKalemi = new Arastirma(
                                isVerisi.Baslik,
                                isVerisi.Aciklama,
                                isVerisi.Konu,
                                isVerisi.OlusturmaTarihi);

                            break;

                        default:

                            throw new InvalidDataException(
                                "Bilinmeyen iş kalemi türü.");
                    }

                    isKalemi.IdGeriYukle(isVerisi.Id);

                    proje.IsKalemiEkle(isKalemi);

                    if (!Enum.IsDefined(isVerisi.Durum))
                    {
                        throw new InvalidDataException(
                            "Geçersiz görev durumu.");
                    }

                    if (isVerisi.AtananCalisanId.HasValue)
                    {
                        Calisan? calisan =
                            _calisanlar.Find(c =>
                                c.Id ==
                                isVerisi.AtananCalisanId.Value);

                        if (calisan == null)
                        {
                            throw new InvalidDataException(
                                "Atanan çalışan bulunamadı.");
                        }

                        if (isVerisi.Durum == IsDurumu.Yapilacak)
                        {
                            throw new InvalidDataException(
                                "Görev durumu ve ataması uyumsuz.");
                        }

                        isKalemi.CalisanaAta(calisan);

                        calisan.IsEkle(isKalemi);

                        if (isVerisi.Durum ==
                            IsDurumu.Tamamlandi)
                        {
                            isKalemi.IsiTamamla();
                        }
                    }
                    else if (isVerisi.Durum !=
                             IsDurumu.Yapilacak)
                    {
                        throw new InvalidDataException(
                            "Atanmamış görevin durumu geçersiz.");
                    }
                }

                _projeler.Add(proje);
            }

            foreach (Calisan calisan in _calisanlar)
            {
                if (calisan.AktifIsSayisi() > 5)
                {
                    throw new InvalidDataException(
                        "Çalışanın aktif iş sınırı aşılmış.");
                }
            }

            Proje.SayaciGuncelle(veri.SonProjeId);

            Calisan.SayaciGuncelle(veri.SonCalisanId);

            IsKalemi.SayaciGuncelle(veri.SonIsId);
        }

        public Proje ProjeBul(int id)
        {
            Proje? proje =
                _projeler.Find(p => p.Id == id);

            if (proje == null)
            {
                throw new GecersizIslemException(
                    "Proje bulunamadı.");
            }

            return proje;
        }

        public void ProjeEkle(Proje proje)
        {
            if (_projeler.Any(p =>
                string.Equals(
                    p.Ad,
                    proje.Ad,
                    StringComparison.CurrentCultureIgnoreCase)))
            {
                throw new GecersizIslemException(
                    "Bu isimde bir proje zaten var.");
            }

            if (proje.IsKalemleri.Count > 0 ||
                proje.Calisanlar.Count > 0)
            {
                throw new GecersizIslemException(
                    "Yeni proje boş olarak oluşturulmalıdır.");
            }

            foreach (Calisan calisan in _calisanlar)
            {
                proje.CalisanEkle(calisan);
            }

            _projeler.Add(proje);

            Kaydet();
        }

        public void ProjeDuzenle(
            int id,
            string ad,
            string aciklama,
            DateTime baslangicTarihi,
            DateTime bitisTarihi)
        {
            Proje proje = ProjeBul(id);

            if (_projeler.Any(p =>
                p.Id != id &&
                string.Equals(
                    p.Ad,
                    ad?.Trim(),
                    StringComparison.CurrentCultureIgnoreCase)))
            {
                throw new GecersizIslemException(
                    "Bu isimde başka bir proje var.");
            }

            proje.BilgileriGuncelle(
                ad ?? "",
                aciklama,
                baslangicTarihi,
                bitisTarihi);

            Kaydet();
        }

        public void ProjeSil(int id)
        {
            Proje proje = ProjeBul(id);

            if (proje.IsKalemleri.Any(
                i => i.Durum != IsDurumu.Tamamlandi))
            {
                throw new GecersizIslemException(
                    "Tamamlanmamış işleri olan proje silinemez.");
            }

            foreach (IsKalemi isKalemi in proje.IsKalemleri)
            {
                if (isKalemi.AtananCalisan != null)
                {
                    isKalemi.AtananCalisan.IsCikar(isKalemi);
                }
            }

            _projeler.Remove(proje);

            Kaydet();
        }

        public void CalisanEkle(Calisan calisan)
        {
            if (_calisanlar.Any(c => c.Id == calisan.Id))
            {
                throw new GecersizIslemException(
                    "Bu çalışan zaten kayıtlı.");
            }

            _calisanlar.Add(calisan);

            foreach (Proje proje in _projeler)
            {
                proje.CalisanEkle(calisan);
            }

            Kaydet();
        }

        public Proje IsinProjesiniBul(int isId)
        {
            Proje? proje =
                _projeler.FirstOrDefault(
                    p => p.IsKalemleri.Any(
                        i => i.Id == isId));

            if (proje == null)
            {
                throw new GecersizIslemException(
                    "İş kalemi bulunamadı.");
            }

            return proje;
        }

        public void IsEkle(
            int projeId,
            IsKalemi isKalemi)
        {
            if (_projeler.Any(p =>
                p.IsKalemleri.Any(
                    i => i.Id == isKalemi.Id)))
            {
                throw new GecersizIslemException(
                    "Bu iş zaten bir projeye kayıtlı.");
            }

            Proje proje = ProjeBul(projeId);

            proje.IsKalemiEkle(isKalemi);

            Kaydet();
        }


        public void IsDuzenle(
            int isId,
            string baslik,
            string aciklama,
            int oncelik,
            bool kritikMi,
            string konu)
        {
            Proje proje = IsinProjesiniBul(isId);

            proje.IsKalemiDuzenle(
                isId,
                baslik,
                aciklama,
                oncelik,
                kritikMi,
                konu);

            Kaydet();
        }

        public void IsSil(int isId)
        {
            Proje proje = IsinProjesiniBul(isId);

            proje.IsKalemiSil(isId);

            Kaydet();
        }

        public void Ata(int isId, int calisanId)
        {
            Proje proje = IsinProjesiniBul(isId);

            proje.Ata(isId, calisanId);

            Kaydet();
        }

        public void Tamamla(int isId)
        {
            Proje proje = IsinProjesiniBul(isId);

            proje.Tamamla(isId);

            Kaydet();
        }

        public int ToplamIsSayisi()
        {
            return _projeler.Sum(
                p => p.IsKalemleri.Count);
        }

        public int TamamlananIsSayisi()
        {
            return _projeler.Sum(
                p => p.TamamlananIsSayisi());
        }

        public int GecikenIsSayisi()
        {
            return _projeler.Sum(
                p => p.GecikenleriGetir().Count);
        }

        public double GenelIlerlemeYuzdesi()
        {
            int toplam = ToplamIsSayisi();

            if (toplam == 0)
            {
                return 0;
            }

            return Math.Round(
                TamamlananIsSayisi() * 100.0 / toplam,
                1);
        }
    }
}