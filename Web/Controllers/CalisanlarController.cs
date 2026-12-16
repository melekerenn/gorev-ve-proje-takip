using Microsoft.AspNetCore.Mvc;
using GorevTakipKonsol.Servisler;
using GorevTakipKonsol.Modeller;
using GorevTakipKonsol.Hatalar;

namespace gorev_ve_proje_takip.Controllers
{
    public class CalisanlarController : Controller
    {
        private readonly ProjeYonetimi _yonetim;

        public CalisanlarController(ProjeYonetimi yonetim)
        {
            _yonetim = yonetim;
        }

        public IActionResult Index(string? arama)
        {
            ViewBag.Arama = arama;

            return View(_yonetim);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(
            string adSoyad,
            string unvan)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    throw new GecersizIslemException(
                        "Lütfen çalışan bilgilerini eksiksiz giriniz.");
                }

                Calisan calisan = new Calisan(
                    adSoyad, unvan);

                _yonetim.CalisanEkle(calisan);

                TempData["Basari"] =
                    "Çalışan başarıyla eklendi.";
            }
            catch (GecersizIslemException ex)
            {
                TempData["Hata"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}