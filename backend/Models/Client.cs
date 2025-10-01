namespace beveikE_backend.Models;

using System.ComponentModel.DataAnnotations;

public class Client
{
    [Key]
    public int id_Naudotojas { get; set; }
    public string? Vardas { get; set; } = string.Empty;
    public string? Pavardė { get; set; } = string.Empty;
}