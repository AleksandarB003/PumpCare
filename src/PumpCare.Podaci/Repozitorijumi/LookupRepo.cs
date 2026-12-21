using Microsoft.EntityFrameworkCore;
using PumpCare.Podaci.Kontekst;
using PumpCare.Podaci.Modeli;

namespace PumpCare.Podaci.Repozitorijumi
{
    public class LookupRepo
    {
        private readonly PumpCareDbContext _kontekst;

        public LookupRepo(PumpCareDbContext kontekst)
        {
            _kontekst = kontekst;
        }

        public List<TipKvaraModel> GetTipoviKvara()
        {
            return _kontekst.TipoviKvara.AsNoTracking().OrderBy(t => t.Id).ToList();
        }

        public List<HitnostModel> GetHitnosti()
        {
            return _kontekst.Hitnosti.AsNoTracking().OrderBy(h => h.Id).ToList();
        }

        public List<PrioritetModel> GetPrioriteti()
        {
            return _kontekst.Prioriteti.AsNoTracking().OrderBy(p => p.Id).ToList();
        }
    }
}