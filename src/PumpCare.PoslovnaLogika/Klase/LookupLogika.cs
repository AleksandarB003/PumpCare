using PumpCare.Podaci.Modeli;
using PumpCare.Podaci.Repozitorijumi;

namespace PumpCare.PoslovnaLogika.Klase
{
    public class LookupLogika
    {
        private readonly LookupRepo _lookupRepo;

        public LookupLogika(LookupRepo lookupRepo)
        {
            _lookupRepo = lookupRepo;
        }

        public List<TipKvaraModel> DajTipoveKvara()
        {
            return _lookupRepo.GetTipoviKvara();
        }

        public List<HitnostModel> DajHitnosti()
        {
            return _lookupRepo.GetHitnosti();
        }

        public List<PrioritetModel> DajPrioritete()
        {
            return _lookupRepo.GetPrioriteti();
        }
    }
}