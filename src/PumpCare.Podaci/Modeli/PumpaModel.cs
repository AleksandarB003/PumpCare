using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PumpCare.Podaci.Modeli
{
    [Table("Pumpa")]
    public class PumpaModel
    {
        [Key]
        public int Id { get; set; }
        public string Sifra { get; set; } = string.Empty;
        public string Naziv { get; set; } = string.Empty;
        public string Lokacija { get; set; } = string.Empty;
        public string? Tip { get; set; }
    }
}