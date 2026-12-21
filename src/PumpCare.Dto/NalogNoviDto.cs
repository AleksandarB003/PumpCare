using System.ComponentModel.DataAnnotations;

namespace PumpCare.Dto
{
    public class NalogNoviDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Prijava je obavezna.")]
        public int PrijavaId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Autor naloga je obavezan.")]
        public int KreiraoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Tehničar je obavezan.")]
        public int DodeljeniTehnicarId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Prioritet je obavezan.")]
        public int PrioritetId { get; set; }

        public DateTime? Rok { get; set; }

        [StringLength(500, ErrorMessage = "Napomena može imati najviše 500 karaktera.")]
        public string? Napomena { get; set; }

        [MinLength(1, ErrorMessage = "Nalog mora imati bar jednu stavku.")]
        public List<StavkaNalogaDto> Stavke { get; set; } = new List<StavkaNalogaDto>();
    }
}