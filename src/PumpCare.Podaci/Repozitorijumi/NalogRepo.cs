using Microsoft.EntityFrameworkCore;
using PumpCare.Podaci.Enumi;
using PumpCare.Podaci.Kontekst;
using PumpCare.Podaci.Modeli;

namespace PumpCare.Podaci.Repozitorijumi
{
    public class NalogRepo
    {
        private readonly PumpCareDbContext _kontekst;

        public NalogRepo(PumpCareDbContext kontekst)
        {
            _kontekst = kontekst;
        }

        private IQueryable<RadniNalogModel> SaVezama()
        {
            return _kontekst.Nalozi
                .Include(n => n.Prijava).ThenInclude(p => p!.Pumpa)
                .Include(n => n.Kreirao)
                .Include(n => n.DodeljeniTehnicar)
                .Include(n => n.Prioritet)
                .Include(n => n.StatusNaloga)
                .Include(n => n.Stavke)
                .AsNoTracking();
        }

        public List<RadniNalogModel> GetAll(StatusNaloga? status = null)
        {
            var upit = SaVezama();
            if (status.HasValue)
            {
                int statusId = (int)status.Value;
                upit = upit.Where(n => n.StatusNalogaId == statusId);
            }
            return upit.OrderByDescending(n => n.DatumKreiranja).ToList();
        }

        public RadniNalogModel? GetById(int id)
        {
            return SaVezama().FirstOrDefault(n => n.Id == id);
        }

        public RadniNalogModel? GetByPrijavaId(int prijavaId)
        {
            return SaVezama().FirstOrDefault(n => n.PrijavaId == prijavaId);
        }

        public int Insert(RadniNalogModel nalog)
        {
            using var transakcija = _kontekst.Database.BeginTransaction();
            try
            {
                PrijavaModel? prijava = _kontekst.Prijave.Find(nalog.PrijavaId);
                if (prijava == null)
                    throw new InvalidOperationException("Prijava ne postoji.");

                nalog.StatusNalogaId = (int)StatusNaloga.Kreiran;
                nalog.DatumKreiranja = DateTime.Now;
                prijava.StatusPrijaveId = (int)StatusPrijave.NalogKreiran;

                _kontekst.Nalozi.Add(nalog);
                _kontekst.SaveChanges();
                transakcija.Commit();
                return nalog.Id;
            }
            catch
            {
                transakcija.Rollback();
                throw;
            }
        }
    }
}