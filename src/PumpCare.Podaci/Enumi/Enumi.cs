namespace PumpCare.Podaci.Enumi
{
    public enum Uloga
    {
        Tehnicar = 1,
        OdgovornoLice = 2
    }

    public enum Hitnost
    {
        Niska = 1,
        Srednja = 2,
        Visoka = 3,
        Kriticna = 4
    }

    public enum Prioritet
    {
        Nizak = 1,
        Srednji = 2,
        Visok = 3,
        Kritican = 4
    }

    public enum TipKvara
    {
        Curenje = 1,
        Pregrevanje = 2,
        Vibracije = 3,
        NeuobicajenaBuka = 4,
        PadPritiska = 5,
        ElektricniKvar = 6,
        Ostalo = 7
    }

    public enum StatusPrijave
    {
        Prijavljena = 1,
        UObradi = 2,
        NalogKreiran = 3,
        UToku = 4,
        Zavrsena = 5,
        Odbacena = 6
    }

    public enum StatusNaloga
    {
        Kreiran = 1,
        UToku = 2,
        Zavrsen = 3,
        Otkazan = 4
    }
}