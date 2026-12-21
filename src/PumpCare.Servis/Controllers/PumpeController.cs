using Microsoft.AspNetCore.Mvc;
using PumpCare.Dto;
using PumpCare.Podaci.Modeli;
using PumpCare.PoslovnaLogika.Klase;

namespace PumpCare.Servis.Controllers
{
    [ApiController]
    [Route("api/pumpe")]
    public class PumpeController : ControllerBase
    {
        private readonly PumpaLogika _logika;

        public PumpeController(PumpaLogika logika)
        {
            _logika = logika;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                List<PumpaModel> lista = _logika.DajPumpe();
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
                PumpaModel? pumpa = _logika.DajPumpu(id);
                if (pumpa == null)
                    return NotFound(new { greska = "Pumpa ne postoji." });

                return Ok(Pretvori(pumpa));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { greska = ex.Message });
            }
        }

        private static PumpaDto Pretvori(PumpaModel p)
        {
            return new PumpaDto
            {
                Id = p.Id,
                Sifra = p.Sifra,
                Naziv = p.Naziv,
                Lokacija = p.Lokacija,
                Tip = p.Tip
            };
        }
    }
}