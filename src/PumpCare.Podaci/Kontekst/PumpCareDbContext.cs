using Microsoft.EntityFrameworkCore;
using PumpCare.Podaci.Modeli;

namespace PumpCare.Podaci.Kontekst
{
    public class PumpCareDbContext : DbContext
    {
        public PumpCareDbContext(DbContextOptions<PumpCareDbContext> opcije) : base(opcije)
        {
        }

        public DbSet<PumpaModel> Pumpe { get; set; }
        public DbSet<KorisnikModel> Korisnici { get; set; }
        public DbSet<PrijavaModel> Prijave { get; set; }
        public DbSet<TipKvaraModel> TipoviKvara { get; set; }
        public DbSet<HitnostModel> Hitnosti { get; set; }
        public DbSet<StatusPrijaveModel> StatusiPrijave { get; set; }
    }
}