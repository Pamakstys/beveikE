using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace beveikE_backend.Models;

public class Fine
{
    [Key]
    public int Id_Bauda { get; set; }
    public int? Tipas { get; set; }
    public bool? Apmoketa { get; set; }

    public double? Suma { get; set; }


    [ForeignKey("Klientas")]
    public int fk_Klientasid_Naudotojas { get; set; }
    public Client Klientas { get; set; } = null!;

    [ForeignKey("Užsakymas")]
    public int fk_Užsakymasid_Užsakymas { get; set; }
    public Order Užsakymas { get; set; } = null!;
}

public enum Baudos_Tipas
{
    Sugadinta_knyga = 1,
    Vėluojama_grąžinti = 2
}