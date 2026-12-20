namespace PumpCare.Dto
{
    public class PrijavaDto
    {
        public int Id { get; set; }
        public int PumpaId { get; set; }
        public string PumpaSifra { get; set; } = string.Empty;
        public string PumpaNaziv { get; set; } = string.Empty;
        public string Tehnicar { get; set; } = string.Empty;
        public string TipKvara { get; set; } = string.Empty;
        public int HitnostId { get; set; }
        public string Hitnost { get; set; } = string.Empty;
        public string Opis { get; set; } = string.Empty;
        public DateTime VremePrijave { get; set; }
        public int StatusPrijaveId { get; set; }
        public string StatusPrijave { get; set; } = string.Empty;
    }
}