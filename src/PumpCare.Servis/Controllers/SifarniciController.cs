using Microsoft.AspNetCore.Mvc;
using PumpCare.Dto;
using PumpCare.PoslovnaLogika.Klase;

namespace PumpCare.Servis.Controllers
{
    [ApiController]
    [Route("api")]
    public class SifarniciController : ControllerBase
    {
        private readonly LookupLogika _logika;

        public SifarniciController(LookupLogika logika)
        {
            _logika = logika;
        }

        [HttpGet("tipovi-kvara")]
        public IActionResult GetTipoviKvara()
        {
            try
            {
                var lista = _logika.DajTipoveKvara()
                    .Select(t => new LookupDto { Id = t.Id, Naziv = t.Naziv })
                    .ToList();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { greska = ex.Message });
            }
        }

        [HttpGet("hitnosti")]
        public IActionResult GetHitnosti()
        {
            try
            {
                var lista = _logika.DajHitnosti()
                    .Select(h => new LookupDto { Id = h.Id, Naziv = h.Naziv })
                    .ToList();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { greska = ex.Message });
            }
        }

        [HttpGet("prioriteti")]
        public IActionResult GetPrioriteti()
        {
            try
            {
                var lista = _logika.DajPrioritete()
                    .Select(p => new LookupDto { Id = p.Id, Naziv = p.Naziv })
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