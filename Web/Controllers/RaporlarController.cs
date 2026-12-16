using Microsoft.AspNetCore.Mvc;
using GorevTakipKonsol.Servisler;

namespace gorev_ve_proje_takip.Controllers
{
    public class RaporlarController : Controller
    {
        private readonly ProjeYonetimi _yonetim;

        public RaporlarController(ProjeYonetimi yonetim)
        {
            _yonetim = yonetim;
        }

        public IActionResult Index()
        {
            return View(_yonetim);
        }
    }
}