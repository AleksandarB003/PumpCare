using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PumpCare.Podaci.Modeli
{
    [Table("RadniNalog")]
    public class RadniNalogModel
    {
        [Key]
        public int Id { get; set; }

        public int PrijavaId { get; set; }
        public int KreiraoId { get; set; }
        public int DodeljeniTehnicarId { get; set; }
        public int PrioritetId { get; set; }
        public int StatusNalogaId { get; set; }
        public DateTime DatumKreiranja { get; set; }
        public DateTime? Rok { get; set; }
        public DateTime? DatumZavrsetka { get; set; }
        public string? Napomena { get; set; }

        public PrijavaModel? Prijava { get; set; }
        public KorisnikModel? Kreirao { get; set; }
        public KorisnikModel? DodeljeniTehnicar { get; set; }
        public PrioritetModel? Prioritet { get; set; }
        public StatusNalogaModel? StatusNaloga { get; set; }

        public List<StavkaNalogaModel> Stavke { get; set; } = new List<StavkaNalogaModel>();
    }
}