namespace PumpCare.PoslovnaLogika.Klase
{
    public class RezultatKreiranja
    {
        public bool Uspeh { get; set; }
        public string Poruka { get; set; } = string.Empty;
        public int Id { get; set; }

        public static RezultatKreiranja Greska(string poruka)
        {
            return new RezultatKreiranja { Uspeh = false, Poruka = poruka };
        }

        public static RezultatKreiranja Uspesno(int id)
        {
            return new RezultatKreiranja { Uspeh = true, Id = id };
        }
    }
}