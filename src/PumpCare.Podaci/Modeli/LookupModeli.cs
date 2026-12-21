using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PumpCare.Podaci.Modeli
{
    public abstract class LookupModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        public string Naziv { get; set; } = string.Empty;
    }

    [Table("TipKvara")]
    public class TipKvaraModel : LookupModel { }

    [Table("Hitnost")]
    public class HitnostModel : LookupModel { }

    [Table("StatusPrijave")]
    public class StatusPrijaveModel : LookupModel { }

    [Table("Prioritet")]
    public class PrioritetModel : LookupModel { }

    [Table("StatusNaloga")]
    public class StatusNalogaModel : LookupModel { }
}