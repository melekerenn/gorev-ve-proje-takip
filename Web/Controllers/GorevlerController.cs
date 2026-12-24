using Microsoft.AspNetCore.Mvc;
using GorevTakipKonsol.Servisler;
using GorevTakipKonsol.Modeller;
using GorevTakipKonsol.Hatalar;

namespace gorev_ve_proje_takip.Controllers
{
    public class GorevlerController : Controller
    {
        private readonly ProjeYonetimi _yonetim;

        public GorevlerController(ProjeYonetimi yonetim)
        {
            _yonetim = yonetim;
        }

        public IActionResult Index(
            int? projeId,
            string? durum,
            string? arama)
        {
            ViewBag.ProjeId = projeId;
            ViewBag.Durum = durum;
            ViewBag.Arama = arama;

            return View(_yonetim);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(
            int projeId,
            int tur,
            string baslik,
            string? aciklama,
            int oncelik,
            bool kritikMi,
            string? konu)
        {
            return IslemYap(() =>
            {
                IsKalemi isKalemi = tur switch
                {
                    1 => new Gorev(
                        baslik,
                        aciklama ?? "",
                        oncelik),

                    2 => new HataKaydi(
                        baslik,
                        aciklama ?? "",
                        kritikMi),

                    3 => new Arastirma(
                        baslik,
                        aciklama ?? "",
                        konu ?? ""),

                    _ => throw new GecersizIslemException(
                        "Geçersiz görev türü.")
                };

                _yonetim.IsEkle(projeId, isKalemi);

            }, "Görev başarıyla oluşturuldu.", projeId);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ata(
            int isId,
            int calisanId,
            int? projeId)
        {
            return IslemYap(() =>
            {
                _yonetim.Ata(isId, calisanId);

            }, "Görev çalışana atandı.", projeId);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Tamamla(
            int isId,
            int? projeId)
        {
            return IslemYap(() =>
            {
                _yonetim.Tamamla(isId);

            }, "Görev tamamlandı.", projeId);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Duzenle(
            int isId,
            string baslik,
            string? aciklama,
            int oncelik,
            bool kritikMi,
            string? konu,
            int? projeId)
        {
            return IslemYap(() =>
            {
                _yonetim.IsDuzenle(
                    isId,
                    baslik,
                    aciklama ?? "",
                    oncelik,
                    kritikMi,
                    konu ?? "");

            }, "Görev başarıyla güncellendi.", projeId);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sil(
            int isId,
            int? projeId)
        {
            return IslemYap(() =>
            {
                _yonetim.IsSil(isId);

            }, "Görev başarıyla silindi.", projeId);
        }

        private IActionResult IslemYap(
            Action islem,
            string mesaj,
            int? projeId)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    throw new GecersizIslemException(
                        "Lütfen bilgileri doğru giriniz.");
                }

                islem();

                TempData["Basari"] = mesaj;
            }
            catch (GecersizIslemException ex)
            {
                TempData["Hata"] = ex.Message;
            }

            return RedirectToAction(
                nameof(Index),
                new { projeId });
        }
    }
}