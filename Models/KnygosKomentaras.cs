using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace beveikE_backend.Models
{
    [Table("Komentaras")]
    public class KnygosKomentaras
    {
        public string tekstas { get; set; } = string.Empty;

        [Key]
        public int id_Komentaras { get; set; }

        [ForeignKey("Knyga")]
        public int fk_Knygaid_Knyga { get; set; }

        [ForeignKey("Klientas")]
        public int fk_Klientasid_Naudotojas { get; set; }
        public Book Knyga { get; set; }
        public Client Klientas { get; set; }
    }
}
