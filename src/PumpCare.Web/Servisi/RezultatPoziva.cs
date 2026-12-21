namespace PumpCare.Web.Servisi
{
    public class RezultatPoziva
    {
        public bool Uspeh { get; set; }
        public string Poruka { get; set; } = string.Empty;
        public int Id { get; set; }

        public static RezultatPoziva Greska(string poruka)
        {
            return new RezultatPoziva { Uspeh = false, Poruka = poruka };
        }

        public static RezultatPoziva Uspesno(int id)
        {
            return new RezultatPoziva { Uspeh = true, Id = id };
        }
    }
}