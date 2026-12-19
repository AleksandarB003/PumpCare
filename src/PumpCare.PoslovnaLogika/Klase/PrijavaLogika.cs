using PumpCare.Podaci.Enumi;
using PumpCare.Podaci.Modeli;
using PumpCare.Podaci.Repozitorijumi;

namespace PumpCare.PoslovnaLogika.Klase
{
    public class PrijavaLogika
    {
        private readonly PrijavaRepo _prijavaRepo;
        private readonly PumpaRepo _pumpaRepo;
        private readonly KorisnikRepo _korisnikRepo;

        public PrijavaLogika(PrijavaRepo prijavaRepo, PumpaRepo pumpaRepo, KorisnikRepo korisnikRepo)
        {
            _prijavaRepo = prijavaRepo;
            _pumpaRepo = pumpaRepo;
            _korisnikRepo = korisnikRepo;
        }

        public RezultatKreiranja KreirajPrijavu(int pumpaId, int tehnicarId, int tipKvaraId, int hitnostId, string? opis)
        {
            if (string.IsNullOrWhiteSpace(opis))
                return RezultatKreiranja.Greska("Opis kvara je obavezan.");

            opis = opis.Trim();
            if (opis.Length > 500)
                return RezultatKreiranja.Greska("Opis može imati najviše 500 karaktera.");

            if (!Enum.IsDefined(typeof(TipKvara), tipKvaraId))
                return RezultatKreiranja.Greska("Nepoznat tip kvara.");

            if (!Enum.IsDefined(typeof(Hitnost), hitnostId))
                return RezultatKreiranja.Greska("Nepoznat nivo hitnosti.");

            if (_pumpaRepo.GetById(pumpaId) == null)
                return RezultatKreiranja.Greska("Pumpa ne postoji.");

            KorisnikModel? tehnicar = _korisnikRepo.GetById(tehnicarId);
            if (tehnicar == null || !tehnicar.Aktivan || tehnicar.UlogaId != (int)Uloga.Tehnicar)
                return RezultatKreiranja.Greska("Prijavu može da podnese samo aktivan tehničar.");

            PrijavaModel prijava = new PrijavaModel
            {
                PumpaId = pumpaId,
                TehnicarId = tehnicarId,
                TipKvaraId = tipKvaraId,
                HitnostId = hitnostId,
                Opis = opis
            };

            int id = _prijavaRepo.Insert(prijava);
            return RezultatKreiranja.Uspesno(id);
        }

        public List<PrijavaModel> DajPrijave(StatusPrijave? status = null)
        {
            return _prijavaRepo.GetAll(status);
        }

        public PrijavaModel? DajPrijavu(int id)
        {
            return _prijavaRepo.GetById(id);
        }
    }
}