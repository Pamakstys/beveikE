using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using beveikE_backend.Models;
using Microsoft.EntityFrameworkCore;
public class Megsta
{
    [ForeignKey("Knyga")]
    public int fk_Knygaid_Knyga { get; set; }
    [ForeignKey("Klientas")]
    public int fk_Klientasid_Naudotojas { get; set; }

    public Book Knyga { get; set; }
    public Client Klientas { get; set; }
}
