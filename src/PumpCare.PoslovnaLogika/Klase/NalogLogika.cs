using PumpCare.Podaci.Enumi;
using PumpCare.Podaci.Modeli;
using PumpCare.Podaci.Repozitorijumi;

namespace PumpCare.PoslovnaLogika.Klase
{
    public class NalogLogika
    {
        private readonly NalogRepo _nalogRepo;
        private readonly PrijavaRepo _prijavaRepo;
        private readonly KorisnikRepo _korisnikRepo;

        public NalogLogika(NalogRepo nalogRepo, PrijavaRepo prijavaRepo, KorisnikRepo korisnikRepo)
        {
            _nalogRepo = nalogRepo;
            _prijavaRepo = prijavaRepo;
            _korisnikRepo = korisnikRepo;
        }

        public RezultatKreiranja KreirajNalog(int prijavaId, int kreiraoId, int dodeljeniTehnicarId,
            int prioritetId, DateTime? rok, string? napomena, List<StavkaNalogaModel> stavke)
        {
            PrijavaModel? prijava = _prijavaRepo.GetById(prijavaId);
            if (prijava == null)
                return RezultatKreiranja.Greska("Prijava ne postoji.");

            if (prijava.StatusPrijaveId != (int)StatusPrijave.Prijavljena &&
                prijava.StatusPrijaveId != (int)StatusPrijave.UObradi)
                return RezultatKreiranja.Greska("Za ovu prijavu se više ne može napraviti nalog.");

            if (_nalogRepo.GetByPrijavaId(prijavaId) != null)
                return RezultatKreiranja.Greska("Za ovu prijavu već postoji radni nalog.");

            KorisnikModel? kreirao = _korisnikRepo.GetById(kreiraoId);
            if (kreirao == null || !kreirao.Aktivan || kreirao.UlogaId != (int)Uloga.OdgovornoLice)
                return RezultatKreiranja.Greska("Nalog može da kreira samo aktivno odgovorno lice.");

            KorisnikModel? tehnicar = _korisnikRepo.GetById(dodeljeniTehnicarId);
            if (tehnicar == null || !tehnicar.Aktivan || tehnicar.UlogaId != (int)Uloga.Tehnicar)
                return RezultatKreiranja.Greska("Nalog se može dodeliti samo aktivnom tehničaru.");

            if (!Enum.IsDefined(typeof(Prioritet), prioritetId))
                return RezultatKreiranja.Greska("Nepoznat prioritet.");

            if (rok.HasValue && rok.Value.Date < DateTime.Today)
                return RezultatKreiranja.Greska("Rok ne može biti u prošlosti.");

            napomena = string.IsNullOrWhiteSpace(napomena) ? null : napomena.Trim();
            if (napomena != null && napomena.Length > 500)
                return RezultatKreiranja.Greska("Napomena može imati najviše 500 karaktera.");

            if (stavke == null || stavke.Count == 0)
                return RezultatKreiranja.Greska("Nalog mora imati bar jednu stavku.");

            foreach (StavkaNalogaModel stavka in stavke)
            {
                if (string.IsNullOrWhiteSpace(stavka.OpisPosla))
                    return RezultatKreiranja.Greska("Opis posla je obavezan za svaku stavku.");

                stavka.OpisPosla = stavka.OpisPosla.Trim();
                if (stavka.OpisPosla.Length > 200)
                    return RezultatKreiranja.Greska("Opis posla može imati najviše 200 karaktera.");

                stavka.UtrosenDeo = string.IsNullOrWhiteSpace(stavka.UtrosenDeo) ? null : stavka.UtrosenDeo.Trim();
                if (stavka.UtrosenDeo != null && stavka.UtrosenDeo.Length > 100)
                    return RezultatKreiranja.Greska("Naziv dela može imati najviše 100 karaktera.");

                if (stavka.Kolicina < 0)
                    return RezultatKreiranja.Greska("Količina ne može biti negativna.");
            }

            RadniNalogModel nalog = new RadniNalogModel
            {
                PrijavaId = prijavaId,
                KreiraoId = kreiraoId,
                DodeljeniTehnicarId = dodeljeniTehnicarId,
                PrioritetId = prioritetId,
                Rok = rok?.Date,
                Napomena = napomena,
                Stavke = stavke
            };

            int id = _nalogRepo.Insert(nalog);
            return RezultatKreiranja.Uspesno(id);
        }

        public List<RadniNalogModel> DajNaloge(StatusNaloga? status = null)
        {
            return _nalogRepo.GetAll(status);
        }

        public RadniNalogModel? DajNalog(int id)
        {
            return _nalogRepo.GetById(id);
        }

        public RadniNalogModel? DajNalogZaPrijavu(int prijavaId)
        {
            return _nalogRepo.GetByPrijavaId(prijavaId);
        }
    }
}