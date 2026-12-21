namespace PumpCare.Dto
{
    public class NalogDto
    {
        public int Id { get; set; }
        public int PrijavaId { get; set; }
        public string PumpaSifra { get; set; } = string.Empty;
        public string PumpaNaziv { get; set; } = string.Empty;
        public string Kreirao { get; set; } = string.Empty;
        public int DodeljeniTehnicarId { get; set; }
        public string DodeljeniTehnicar { get; set; } = string.Empty;
        public int PrioritetId { get; set; }
        public string Prioritet { get; set; } = string.Empty;
        public int StatusNalogaId { get; set; }
        public string StatusNaloga { get; set; } = string.Empty;
        public DateTime DatumKreiranja { get; set; }
        public DateTime? Rok { get; set; }
        public DateTime? DatumZavrsetka { get; set; }
        public string? Napomena { get; set; }
        public List<StavkaNalogaDto> Stavke { get; set; } = new List<StavkaNalogaDto>();
    }
}