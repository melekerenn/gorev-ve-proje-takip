using Microsoft.AspNetCore.Mvc;
using GorevTakipKonsol.Servisler;
using GorevTakipKonsol.Hatalar;

namespace gorev_ve_proje_takip.Controllers
{
    public class ProjelerController : Controller
    {
        private readonly ProjeYonetimi _yonetim;

        public ProjelerController(ProjeYonetimi yonetim)
        {
            _yonetim = yonetim;
        }

        public IActionResult Index()
        {
            return View(_yonetim);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ekle(
            string ad,
            string? aciklama,
            DateTime baslangicTarihi,
            DateTime bitisTarihi)
        {
            return IslemYap(() =>
            {
                Proje proje = new Proje(
                    ad,
                    aciklama ?? "",
                    baslangicTarihi,
                    bitisTarihi);

                _yonetim.ProjeEkle(proje);

            }, "Proje başarıyla oluşturuldu.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Duzenle(
            int id,
            string ad,
            string? aciklama,
            DateTime baslangicTarihi,
            DateTime bitisTarihi)
        {
            return IslemYap(() =>
            {
                _yonetim.ProjeDuzenle(
                    id,
                    ad,
                    aciklama ?? "",
                    baslangicTarihi,
                    bitisTarihi);

            }, "Proje başarıyla güncellendi.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Sil(int id)
        {
            return IslemYap(() =>
            {
                _yonetim.ProjeSil(id);

            }, "Proje başarıyla silindi.");
        }

        private IActionResult IslemYap(
            Action islem,
            string mesaj)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    throw new GecersizIslemException(
                        "Lütfen bilgileri doğru ve eksiksiz giriniz.");
                }

                islem();

                TempData["Basari"] = mesaj;
            }
            catch (GecersizIslemException ex)
            {
                TempData["Hata"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}