namespace PumpCare.Dto
{
    public class PumpaDto
    {
        public int Id { get; set; }
        public string Sifra { get; set; } = string.Empty;
        public string Naziv { get; set; } = string.Empty;
        public string Lokacija { get; set; } = string.Empty;
        public string? Tip { get; set; }
    }
}