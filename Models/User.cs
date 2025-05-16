namespace beveikE_backend.Models;

using System.ComponentModel.DataAnnotations;

public class User
{
    [Key]
    public int id_Naudotojas { get; set; }
    public string? El_paštas { get; set; } = string.Empty;
    public string? Slaptažodis { get; set; } = string.Empty;
}