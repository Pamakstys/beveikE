namespace beveikE_backend.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Atsakymas
{
    [Key]
    public int id_Atsakymas { get; set; }

    public string tekstas { get; set; } // Nebūtinas, jeigu saugoma tik variantuose

    [ForeignKey("Klientas")]
    public int fk_Klientasid_Naudotojas { get; set; }
    public Client Klientas { get; set; }

    public ICollection<Atsakymo_variantas> AtsakymoVariantai { get; set; }
}
