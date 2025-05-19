using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace beveikE_backend.Models;

public class Turi
{
    [ForeignKey("Žanras")]
    public int fk_Žanrasid_Žanras { get; set; }
    [ForeignKey("Knyga")]
    public int fk_Knygaid_Knyga { get; set; }
    public Zanras Žanras { get; set; } = null!;
    public Book Knyga { get; set; } = null!;
}