using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PumpCare.Podaci.Modeli
{
    [Table("Korisnik")]
    public class KorisnikModel
    {
        [Key]
        public int Id { get; set; }
        public string KorisnickoIme { get; set; } = string.Empty;
        public string LozinkaHash { get; set; } = string.Empty;
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public int UlogaId { get; set; }
        public bool Aktivan { get; set; }
    }
}