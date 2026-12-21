using PumpCare.Podaci.Modeli;
using PumpCare.Podaci.Repozitorijumi;

namespace PumpCare.PoslovnaLogika.Klase
{
    public class KorisnikLogika
    {
        private readonly KorisnikRepo _korisnikRepo;

        public KorisnikLogika(KorisnikRepo korisnikRepo)
        {
            _korisnikRepo = korisnikRepo;
        }

        public KorisnikModel? Prijava(string korisnickoIme, string lozinka)
        {
            if (string.IsNullOrWhiteSpace(korisnickoIme) || string.IsNullOrEmpty(lozinka))
                return null;

            KorisnikModel? korisnik = _korisnikRepo.GetByKorisnickoIme(korisnickoIme.Trim());
            if (korisnik == null || !korisnik.Aktivan)
                return null;

            bool ispravna = BCrypt.Net.BCrypt.Verify(lozinka, korisnik.LozinkaHash);
            return ispravna ? korisnik : null;
        }

        public List<KorisnikModel> DajTehnicare()
        {
            return _korisnikRepo.GetTehnicari();
        }
    }
}