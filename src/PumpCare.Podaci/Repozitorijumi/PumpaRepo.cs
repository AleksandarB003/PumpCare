using Microsoft.EntityFrameworkCore;
using PumpCare.Podaci.Kontekst;
using PumpCare.Podaci.Modeli;

namespace PumpCare.Podaci.Repozitorijumi
{
    public class PumpaRepo
    {
        private readonly PumpCareDbContext _kontekst;

        public PumpaRepo(PumpCareDbContext kontekst)
        {
            _kontekst = kontekst;
        }

        public List<PumpaModel> GetAll()
        {
            return _kontekst.Pumpe.AsNoTracking().OrderBy(p => p.Sifra).ToList();
        }

        public PumpaModel? GetById(int id)
        {
            return _kontekst.Pumpe.AsNoTracking().FirstOrDefault(p => p.Id == id);
        }
    }
}