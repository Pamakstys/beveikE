using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace beveikE_backend.Models;

public class Bookcase
{
    [Key]
    public int id_Lentyna { get; set; }
    public double? Ilgis { get; set; }
    public double? Aukštis { get; set; }
    public double? Plotis { get; set; }

    [ForeignKey("Worker")]
    public int fk_Darbuotojasid_Naudotojas { get; set; }

    public Worker Worker { get; set; }
}