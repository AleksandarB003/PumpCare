using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PumpCare.Podaci.Modeli
{
    [Table("Prijava")]
    public class PrijavaModel
    {
        [Key]
        public int Id { get; set; }

        public int PumpaId { get; set; }
        public int TehnicarId { get; set; }
        public int TipKvaraId { get; set; }
        public int HitnostId { get; set; }
        public string Opis { get; set; } = string.Empty;
        public DateTime VremePrijave { get; set; }
        public int StatusPrijaveId { get; set; }

        public PumpaModel? Pumpa { get; set; }
        public KorisnikModel? Tehnicar { get; set; }
        public TipKvaraModel? TipKvara { get; set; }
        public HitnostModel? Hitnost { get; set; }
        public StatusPrijaveModel? StatusPrijave { get; set; }
    }
}