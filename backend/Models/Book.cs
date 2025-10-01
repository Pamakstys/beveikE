using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace beveikE_backend.Models;

public class Book
{
    [Key]
    public int id_Knyga { get; set; }
    public string? Pavadinimas { get; set; } = string.Empty;
    public string? Autorius { get; set; } = string.Empty;
    public double? Reitingas { get; set; }
    public double? Kaina { get; set; }
    public int? Likutis { get; set; }
    public double? Ilgis { get; set; }
    public double? Plotis { get; set; }
    public double? Aukštis { get; set; }
    public Knygos_statusas? Statusas { get; set; }

    [ForeignKey("Lentyna")]
    public int? fk_Lentynaid_Lentyna { get; set; }
    public Bookcase? Lentyna { get; set; }
}
public enum Knygos_statusas
{
    Laisva = 1,
    Uzsakyta = 2,
    Grazinta = 3,
    Neuzregistruota = 4,
    Uzregistruota = 5
}