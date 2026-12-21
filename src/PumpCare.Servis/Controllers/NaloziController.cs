using Microsoft.AspNetCore.Mvc;
using PumpCare.Dto;
using PumpCare.Podaci.Enumi;
using PumpCare.Podaci.Modeli;
using PumpCare.PoslovnaLogika.Klase;

namespace PumpCare.Servis.Controllers
{
    [ApiController]
    [Route("api/nalozi")]
    public class NaloziController : ControllerBase
    {
        private readonly NalogLogika _logika;

        public NaloziController(NalogLogika logika)
        {
            _logika = logika;
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] int? statusId)
        {
            try
            {
                StatusNaloga? status = null;
                if (statusId.HasValue)
                {
                    if (!Enum.IsDefined(typeof(StatusNaloga), statusId.Value))
                        return BadRequest(new { greska = "Nepoznat status naloga." });
                    status = (StatusNaloga)statusId.Value;
                }

                List<RadniNalogModel> lista = _logika.DajNaloge(status);
                return Ok(lista.Select(Pretvori).ToList());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { greska = ex.Message });
            }
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            try
            {
                RadniNalogModel? nalog = _logika.DajNalog(id);
                if (nalog == null)
                    return NotFound(new { greska = "Nalog ne postoji." });

                return Ok(Pretvori(nalog));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { greska = ex.Message });
            }
        }

        [HttpGet("prijava/{prijavaId:int}")]
        public IActionResult GetByPrijava(int prijavaId)
        {
            try
            {
                RadniNalogModel? nalog = _logika.DajNalogZaPrijavu(prijavaId);
                if (nalog == null)
                    return NotFound(new { greska = "Za ovu prijavu nema naloga." });

                return Ok(Pretvori(nalog));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { greska = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult Kreiraj([FromBody] NalogNoviDto dto)
        {
            try
            {
                List<StavkaNalogaModel> stavke = dto.Stavke
                    .Select(s => new StavkaNalogaModel
                    {
                        OpisPosla = s.OpisPosla,
                        UtrosenDeo = s.UtrosenDeo,
                        Kolicina = s.Kolicina
                    })
                    .ToList();

                RezultatKreiranja rezultat = _logika.KreirajNalog(
                    dto.PrijavaId, dto.KreiraoId, dto.DodeljeniTehnicarId,
                    dto.PrioritetId, dto.Rok, dto.Napomena, stavke);

                if (!rezultat.Uspeh)
                    return BadRequest(new { greska = rezultat.Poruka });

                return CreatedAtAction(nameof(GetById), new { id = rezultat.Id }, new { id = rezultat.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { greska = ex.Message });
            }
        }

        private static NalogDto Pretvori(RadniNalogModel n)
        {
            return new NalogDto
            {
                Id = n.Id,
                PrijavaId = n.PrijavaId,
                PumpaSifra = n.Prijava?.Pumpa?.Sifra ?? "",
                PumpaNaziv = n.Prijava?.Pumpa?.Naziv ?? "",
                Kreirao = n.Kreirao != null ? n.Kreirao.Ime + " " + n.Kreirao.Prezime : "",
                DodeljeniTehnicarId = n.DodeljeniTehnicarId,
                DodeljeniTehnicar = n.DodeljeniTehnicar != null ? n.DodeljeniTehnicar.Ime + " " + n.DodeljeniTehnicar.Prezime : "",
                PrioritetId = n.PrioritetId,
                Prioritet = n.Prioritet?.Naziv ?? "",
                StatusNalogaId = n.StatusNalogaId,
                StatusNaloga = n.StatusNaloga?.Naziv ?? "",
                DatumKreiranja = n.DatumKreiranja,
                Rok = n.Rok,
                DatumZavrsetka = n.DatumZavrsetka,
                Napomena = n.Napomena,
                Stavke = n.Stavke
                    .Select(s => new StavkaNalogaDto
                    {
                        OpisPosla = s.OpisPosla,
                        UtrosenDeo = s.UtrosenDeo,
                        Kolicina = s.Kolicina
                    })
                    .ToList()
            };
        }
    }
}