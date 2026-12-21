using Microsoft.AspNetCore.Mvc;
using PumpCare.Dto;
using PumpCare.Podaci.Enumi;
using PumpCare.Podaci.Modeli;
using PumpCare.PoslovnaLogika.Klase;

namespace PumpCare.Servis.Controllers
{
    [ApiController]
    [Route("api/korisnici")]
    public class KorisniciController : ControllerBase
    {
        private readonly KorisnikLogika _logika;

        public KorisniciController(KorisnikLogika logika)
        {
            _logika = logika;
        }

        [HttpPost("prijava")]
        public IActionResult Prijava([FromBody] PrijavaKorisnikaDto dto)
        {
            try
            {
                KorisnikModel? korisnik = _logika.Prijava(dto.KorisnickoIme, dto.Lozinka);
                if (korisnik == null)
                    return Unauthorized(new { greska = "Pogrešno korisničko ime ili lozinka." });

                string nazivUloge = korisnik.UlogaId == (int)Uloga.OdgovornoLice ? "Odgovorno lice" : "Tehničar";

                return Ok(new KorisnikDto
                {
                    Id = korisnik.Id,
                    KorisnickoIme = korisnik.KorisnickoIme,
                    Ime = korisnik.Ime,
                    Prezime = korisnik.Prezime,
                    UlogaId = korisnik.UlogaId,
                    Uloga = nazivUloge
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { greska = ex.Message });
            }
        }

        [HttpGet("tehnicari")]
        public IActionResult GetTehnicari()
        {
            try
            {
                var lista = _logika.DajTehnicare()
                    .Select(k => new KorisnikDto
                    {
                        Id = k.Id,
                        KorisnickoIme = k.KorisnickoIme,
                        Ime = k.Ime,
                        Prezime = k.Prezime,
                        UlogaId = k.UlogaId,
                        Uloga = "Tehničar"
                    })
                    .ToList();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { greska = ex.Message });
            }
        }
    }
}