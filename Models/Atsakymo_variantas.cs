using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace beveikE_backend.Models;

public class Atsakymo_variantas
{
    [Key]
    public int id_Atsakymo_variantas { get; set; }

    [Required]
    public string tekstas { get; set; }

    [ForeignKey("Atsakymas")]
    public int fk_Atsakymasid_Atsakymas { get; set; }
    public Atsakymas Atsakymas { get; set; }

    [ForeignKey("Klausimas")]
    public int fk_Klausimasid_Klausimas { get; set; }
    public Klausimas Klausimas { get; set; }

    // Jei reikia nuorodos į apklausą iš variantų
    [ForeignKey(nameof(Apklausa))]
    public int fk_Klausimasfk_Apklausaid_Apklausa { get; set; }
    public Apklausa Apklausa { get; set; }
}
