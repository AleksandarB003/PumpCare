using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PumpCare.Dto;
using PumpCare.Web.Servisi;
using PumpCare.Web.ViewModels;

namespace PumpCare.Web.Controllers
{
    [Authorize]
    public class NaloziController : Controller
    {
        private const int Prijavljena = 1;
        private const int UObradi = 2;

        private readonly PumpCareKlijent _klijent;

        public NaloziController(PumpCareKlijent klijent)
        {
            _klijent = klijent;
        }

        public async Task<IActionResult> Index(int? statusId)
        {
            ViewBag.StatusId = statusId;
            ViewBag.Greska = TempData["Greska"];

            try
            {
                List<NalogDto> lista = await _klijent.DajNalogeAsync(statusId);
                return View(lista);
            }
            catch (HttpRequestException)
            {
                ViewBag.Greska = "Servis trenutno nije dostupan.";
                return View(new List<NalogDto>());
            }
        }

        public async Task<IActionResult> Detalji(int id)
        {
            ViewBag.Poruka = TempData["Poruka"];

            try
            {
                NalogDto? nalog = await _klijent.DajNalogAsync(id);
                if (nalog == null)
                    return NotFound();

                return View(nalog);
            }
            catch (HttpRequestException)
            {
                TempData["Greska"] = "Servis trenutno nije dostupan.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Kreiraj(int prijavaId)
        {
            try
            {
                PrijavaDto? prijava = await _klijent.DajPrijavuAsync(prijavaId);
                if (prijava == null)
                    return NotFound();

                if (prijava.StatusPrijaveId != Prijavljena && prijava.StatusPrijaveId != UObradi)
                {
                    TempData["Greska"] = "Za ovu prijavu se ne može napraviti nalog.";
                    return RedirectToAction("Detalji", "Prijave", new { id = prijavaId });
                }

                NalogViewModel model = new NalogViewModel { PrijavaId = prijavaId };
                for (int i = 0; i < 3; i++)
                    model.Stavke.Add(new StavkaViewModel());

                await PopuniFormu(model);
                return View(model);
            }
            catch (HttpRequestException)
            {
                TempData["Greska"] = "Servis trenutno nije dostupan.";
                return RedirectToAction("Index", "Prijave");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Kreiraj(NalogViewModel model)
        {
            try
            {
                List<StavkaViewModel> stavke = model.Stavke
                    .Where(s => !string.IsNullOrWhiteSpace(s.OpisPosla) || !string.IsNullOrWhiteSpace(s.UtrosenDeo))
                    .ToList();

                if (stavke.Count == 0)
                    ModelState.AddModelError("", "Nalog mora imati bar jednu stavku.");
                else if (stavke.Any(s => string.IsNullOrWhiteSpace(s.OpisPosla)))
                    ModelState.AddModelError("", "Opis posla je obavezan za svaku stavku.");

                if (!ModelState.IsValid)
                {
                    await PopuniFormu(model);
                    return View(model);
                }

                NalogNoviDto dto = new NalogNoviDto
                {
                    PrijavaId = model.PrijavaId,
                    KreiraoId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                    DodeljeniTehnicarId = model.DodeljeniTehnicarId,
                    PrioritetId = model.PrioritetId,
                    Rok = model.Rok,
                    Napomena = model.Napomena,
                    Stavke = stavke.Select(s => new StavkaNalogaDto
                    {
                        OpisPosla = s.OpisPosla!.Trim(),
                        UtrosenDeo = s.UtrosenDeo,
                        Kolicina = s.Kolicina
                    }).ToList()
                };

                RezultatPoziva rezultat = await _klijent.KreirajNalogAsync(dto);
                if (!rezultat.Uspeh)
                {
                    ModelState.AddModelError("", rezultat.Poruka);
                    await PopuniFormu(model);
                    return View(model);
                }

                TempData["Poruka"] = "Radni nalog je kreiran.";
                return RedirectToAction(nameof(Detalji), new { id = rezultat.Id });
            }
            catch (HttpRequestException)
            {
                TempData["Greska"] = "Servis trenutno nije dostupan.";
                return RedirectToAction("Index", "Prijave");
            }
        }

        private async Task PopuniFormu(NalogViewModel model)
        {
            model.Prijava = await _klijent.DajPrijavuAsync(model.PrijavaId);

            List<KorisnikDto> tehnicari = await _klijent.DajTehnicareAsync();
            model.Tehnicari = tehnicari
                .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Ime + " " + t.Prezime })
                .ToList();

            List<LookupDto> prioriteti = await _klijent.DajPrioritetiAsync();
            model.Prioriteti = prioriteti
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = p.Naziv })
                .ToList();

            if (model.Stavke.Count == 0)
                model.Stavke.Add(new StavkaViewModel());
        }
    }
}