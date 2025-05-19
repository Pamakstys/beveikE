namespace beveikE_backend.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Klausimas
{
    [Key]
    public int id_Klausimas { get; set; }

    [Required]
    public string tekstas { get; set; }

    [ForeignKey("Apklausa")]
    public int fk_Apklausaid_Apklausa { get; set; }
    public Apklausa Apklausa { get; set; }

    public ICollection<Atsakymo_variantas> AtsakymoVariantai { get; set; }
}
