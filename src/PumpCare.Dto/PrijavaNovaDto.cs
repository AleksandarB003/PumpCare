using System.ComponentModel.DataAnnotations;

namespace PumpCare.Dto
{
    public class PrijavaNovaDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Pumpa je obavezna.")]
        public int PumpaId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Tehničar je obavezan.")]
        public int TehnicarId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Tip kvara je obavezan.")]
        public int TipKvaraId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Hitnost je obavezna.")]
        public int HitnostId { get; set; }

        [Required(ErrorMessage = "Opis kvara je obavezan.")]
        [StringLength(500, ErrorMessage = "Opis može imati najviše 500 karaktera.")]
        public string Opis { get; set; } = string.Empty;
    }
}