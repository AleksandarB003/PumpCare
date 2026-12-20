using PumpCare.Podaci.Modeli;
using PumpCare.Podaci.Repozitorijumi;

namespace PumpCare.PoslovnaLogika.Klase
{
    public class PumpaLogika
    {
        private readonly PumpaRepo _pumpaRepo;

        public PumpaLogika(PumpaRepo pumpaRepo)
        {
            _pumpaRepo = pumpaRepo;
        }

        public List<PumpaModel> DajPumpe()
        {
            return _pumpaRepo.GetAll();
        }

        public PumpaModel? DajPumpu(int id)
        {
            return _pumpaRepo.GetById(id);
        }
    }
}