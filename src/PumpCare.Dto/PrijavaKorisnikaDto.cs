using System.ComponentModel.DataAnnotations;

namespace PumpCare.Dto
{
    public class PrijavaKorisnikaDto
    {
        [Required(ErrorMessage = "Korisničko ime je obavezno.")]
        public string KorisnickoIme { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lozinka je obavezna.")]
        public string Lozinka { get; set; } = string.Empty;
    }
}