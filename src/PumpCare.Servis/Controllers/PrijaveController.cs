using Microsoft.AspNetCore.Mvc;
using PumpCare.Dto;
using PumpCare.Podaci.Enumi;
using PumpCare.Podaci.Modeli;
using PumpCare.PoslovnaLogika.Klase;

namespace PumpCare.Servis.Controllers
{
    [ApiController]
    [Route("api/prijave")]
    public class PrijaveController : ControllerBase
    {
        private readonly PrijavaLogika _logika;

        public PrijaveController(PrijavaLogika logika)
        {
            _logika = logika;
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] int? statusId)
        {
            try
            {
                StatusPrijave? status = null;
                if (statusId.HasValue)
                {
                    if (!Enum.IsDefined(typeof(StatusPrijave), statusId.Value))
                        return BadRequest(new { greska = "Nepoznat status prijave." });
                    status = (StatusPrijave)statusId.Value;
                }

                List<PrijavaModel> lista = _logika.DajPrijave(status);
                return Ok(lista.Select(Pretvori).ToList());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { greska = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                PrijavaModel? prijava = _logika.DajPrijavu(id);
                if (prijava == null)
                    return NotFound(new { greska = "Prijava ne postoji." });

                return Ok(Pretvori(prijava));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { greska = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult Kreiraj([FromBody] PrijavaNovaDto dto)
        {
            try
            {
                RezultatKreiranja rezultat = _logika.KreirajPrijavu(
                    dto.PumpaId, dto.TehnicarId, dto.TipKvaraId, dto.HitnostId, dto.Opis);

                if (!rezultat.Uspeh)
                    return BadRequest(new { greska = rezultat.Poruka });

                return CreatedAtAction(nameof(GetById), new { id = rezultat.Id }, new { id = rezultat.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { greska = ex.Message });
            }
        }

        private static PrijavaDto Pretvori(PrijavaModel p)
        {
            return new PrijavaDto
            {
                Id = p.Id,
                PumpaId = p.PumpaId,
                PumpaSifra = p.Pumpa?.Sifra ?? "",
                PumpaNaziv = p.Pumpa?.Naziv ?? "",
                Tehnicar = p.Tehnicar != null ? p.Tehnicar.Ime + " " + p.Tehnicar.Prezime : "",
                TipKvara = p.TipKvara?.Naziv ?? "",
                HitnostId = p.HitnostId,
                Hitnost = p.Hitnost?.Naziv ?? "",
                Opis = p.Opis,
                VremePrijave = p.VremePrijave,
                StatusPrijaveId = p.StatusPrijaveId,
                StatusPrijave = p.StatusPrijave?.Naziv ?? ""
            };
        }
    }
}