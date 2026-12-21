using System.ComponentModel.DataAnnotations;

namespace PumpCare.Dto
{
    public class StavkaNalogaDto
    {
        [Required(ErrorMessage = "Opis posla je obavezan.")]
        [StringLength(200, ErrorMessage = "Opis posla može imati najviše 200 karaktera.")]
        public string OpisPosla { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Naziv dela može imati najviše 100 karaktera.")]
        public string? UtrosenDeo { get; set; }

        [Range(0, 10000, ErrorMessage = "Količina ne može biti negativna.")]
        public int Kolicina { get; set; }
    }
}