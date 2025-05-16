namespace beveikE_backend.Models;

using System.ComponentModel.DataAnnotations;

public class Worker 
{
    [Key]
    public int id_Naudotojas { get; set; }
    public string? Telefonas { get; set; } = string.Empty;
}