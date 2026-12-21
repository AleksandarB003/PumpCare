namespace PumpCare.Dto
{
    public class KorisnikDto
    {
        public int Id { get; set; }
        public string KorisnickoIme { get; set; } = string.Empty;
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public int UlogaId { get; set; }
        public string Uloga { get; set; } = string.Empty;
    }
}