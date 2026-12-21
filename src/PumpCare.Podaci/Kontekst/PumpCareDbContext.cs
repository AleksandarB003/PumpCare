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
        public DbSet<RadniNalogModel> Nalozi { get; set; }
        public DbSet<StavkaNalogaModel> Stavke { get; set; }
        public DbSet<PrioritetModel> Prioriteti { get; set; }
        public DbSet<StatusNalogaModel> StatusiNaloga { get; set; }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<RadniNalogModel>()
              .HasOne(n => n.Kreirao)
              .WithMany()
              .HasForeignKey(n => n.KreiraoId);

            mb.Entity<RadniNalogModel>()
              .HasOne(n => n.DodeljeniTehnicar)
              .WithMany()
              .HasForeignKey(n => n.DodeljeniTehnicarId);

            mb.Entity<RadniNalogModel>()
              .HasMany(n => n.Stavke)
              .WithOne()
              .HasForeignKey(s => s.RadniNalogId);
        }
    }
}