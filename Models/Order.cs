using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace beveikE_backend.Models;

public class Order
{
    [Key]
    public int Id_Užsakymas { get; set; }
    public DateTime? Užsakymo_data { get; set; }
    public bool? Ar_tinkama_būklė { get; set; }
    public DateTime? PA_data { get; set; }
    public DateTime? Pabaigos_data { get; set; }
    public bool? Ar_pratęstas { get; set; }
    public Užsakymo_būsena? būsena { get; set; }

    [ForeignKey("Klientas")]
    public int fk_Klientasid_Naudotojas { get; set; }
    public Client Klientas { get; set; } = null!;
    
    [ForeignKey("Knyga")]
    public int fk_Knygaid_Knyga { get; set; }
    public Book Knyga { get; set; } = null!;

}

public enum Užsakymo_būsena
{
    Aktyvi = 1,
    Laukiama = 2,
    Baigta = 3,
    Vėluojama = 4
}