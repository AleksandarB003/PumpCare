using Microsoft.EntityFrameworkCore;
using PumpCare.Podaci.Kontekst;
using PumpCare.Podaci.Modeli;
using PumpCare.Podaci.Enumi;

namespace PumpCare.Podaci.Repozitorijumi
{
    public class KorisnikRepo
    {
        private readonly PumpCareDbContext _kontekst;

        public KorisnikRepo(PumpCareDbContext kontekst)
        {
            _kontekst = kontekst;
        }

        public KorisnikModel? GetById(int id)
        {
            return _kontekst.Korisnici.AsNoTracking().FirstOrDefault(k => k.Id == id);
        }

        public KorisnikModel? GetByKorisnickoIme(string korisnickoIme)
        {
            return _kontekst.Korisnici.AsNoTracking().FirstOrDefault(k => k.KorisnickoIme == korisnickoIme);
        }

        public List<KorisnikModel> GetTehnicari()
        {
            int tehnicarId = (int)Uloga.Tehnicar;
            return _kontekst.Korisnici.AsNoTracking()
                .Where(k => k.UlogaId == tehnicarId && k.Aktivan)
                .OrderBy(k => k.Prezime).ThenBy(k => k.Ime)
                .ToList();
        }
    }
}