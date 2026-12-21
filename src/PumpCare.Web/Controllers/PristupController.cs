using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using PumpCare.Dto;
using PumpCare.Web.Servisi;
using PumpCare.Web.ViewModels;

namespace PumpCare.Web.Controllers
{
    public class PristupController : Controller
    {
        private const int OdgovornoLiceId = 2;

        private readonly PumpCareKlijent _klijent;

        public PristupController(PumpCareKlijent klijent)
        {
            _klijent = klijent;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Prijave");

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                KorisnikDto? korisnik = await _klijent.PrijaviKorisnikaAsync(new PrijavaKorisnikaDto
                {
                    KorisnickoIme = model.KorisnickoIme,
                    Lozinka = model.Lozinka
                });

                if (korisnik == null)
                {
                    ModelState.AddModelError("", "Pogrešno korisničko ime ili lozinka.");
                    return View(model);
                }

                if (korisnik.UlogaId != OdgovornoLiceId)
                {
                    ModelState.AddModelError("", "Web aplikacija je namenjena odgovornom licu.");
                    return View(model);
                }

                List<Claim> podaci = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, korisnik.Id.ToString()),
                    new Claim(ClaimTypes.Name, korisnik.KorisnickoIme),
                    new Claim("ImePrezime", korisnik.Ime + " " + korisnik.Prezime),
                    new Claim(ClaimTypes.Role, korisnik.Uloga)
                };

                ClaimsIdentity identitet = new ClaimsIdentity(podaci, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identitet));

                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    return Redirect(model.ReturnUrl);

                return RedirectToAction("Index", "Prijave");
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError("", "Servis trenutno nije dostupan.");
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Odjava()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }
    }
}