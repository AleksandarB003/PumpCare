using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PumpCare.Dto;
using PumpCare.Web.Servisi;

namespace PumpCare.Web.Controllers
{
    [Authorize]
    public class PrijaveController : Controller
    {
        private readonly PumpCareKlijent _klijent;

        public PrijaveController(PumpCareKlijent klijent)
        {
            _klijent = klijent;
        }

        public async Task<IActionResult> Index(int? statusId)
        {
            ViewBag.StatusId = statusId;
            ViewBag.Greska = TempData["Greska"];

            try
            {
                List<PrijavaDto> lista = await _klijent.DajPrijaveAsync(statusId);
                return View(lista);
            }
            catch (HttpRequestException)
            {
                ViewBag.Greska = "Servis trenutno nije dostupan.";
                return View(new List<PrijavaDto>());
            }
        }

        public async Task<IActionResult> Detalji(int id)
        {
            try
            {
                PrijavaDto? prijava = await _klijent.DajPrijavuAsync(id);
                if (prijava == null)
                    return NotFound();

                NalogDto? nalog = await _klijent.DajNalogZaPrijavuAsync(id);
                ViewBag.NalogId = nalog?.Id;
                ViewBag.Greska = TempData["Greska"];

                return View(prijava);
            }
            catch (HttpRequestException)
            {
                TempData["Greska"] = "Servis trenutno nije dostupan.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}