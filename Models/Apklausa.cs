namespace beveikE_backend.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Apklausa
{
    [Key]
    public int id_Apklausa { get; set; }

    [Required]
    public string pavadinimas { get; set; }

    [ForeignKey("Administratorius")]
    public int fk_Administratoriusid_Naudotojas { get; set; }
    public User Administratorius { get; set; }

    public ICollection<Klausimas> Klausimai { get; set; }
}
