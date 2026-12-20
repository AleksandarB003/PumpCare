using Microsoft.EntityFrameworkCore;
using PumpCare.Podaci.Enumi;
using PumpCare.Podaci.Kontekst;
using PumpCare.Podaci.Modeli;

namespace PumpCare.Podaci.Repozitorijumi
{
    public class PrijavaRepo
    {
        private readonly PumpCareDbContext _kontekst;

        public PrijavaRepo(PumpCareDbContext kontekst)
        {
            _kontekst = kontekst;
        }

        private IQueryable<PrijavaModel> SaVezama()
        {
            return _kontekst.Prijave
                .Include(p => p.Pumpa)
                .Include(p => p.Tehnicar)
                .Include(p => p.TipKvara)
                .Include(p => p.Hitnost)
                .Include(p => p.StatusPrijave)
                .AsNoTracking();
        }

        public List<PrijavaModel> GetAll(StatusPrijave? status = null)
        {
            var upit = SaVezama();
            if (status.HasValue)
            {
                int statusId = (int)status.Value;
                upit = upit.Where(p => p.StatusPrijaveId == statusId);
            }
            return upit.OrderByDescending(p => p.VremePrijave).ToList();
        }

        public PrijavaModel? GetById(int id)
        {
            return SaVezama().FirstOrDefault(p => p.Id == id);
        }

        public int Insert(PrijavaModel prijava)
        {
            prijava.StatusPrijaveId = (int)StatusPrijave.Prijavljena;
            prijava.VremePrijave = DateTime.Now;
            _kontekst.Prijave.Add(prijava);
            _kontekst.SaveChanges();
            return prijava.Id;
        }
    }
}