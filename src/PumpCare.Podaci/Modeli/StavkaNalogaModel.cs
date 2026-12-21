using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PumpCare.Podaci.Modeli
{
    [Table("StavkaNaloga")]
    public class StavkaNalogaModel
    {
        [Key]
        public int Id { get; set; }
        public int RadniNalogId { get; set; }
        public string OpisPosla { get; set; } = string.Empty;
        public string? UtrosenDeo { get; set; }
        public int Kolicina { get; set; }
    }
}