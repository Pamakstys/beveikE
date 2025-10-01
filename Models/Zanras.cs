using System.ComponentModel.DataAnnotations;

public class Zanras
{
    [Key]
    public int id_Žanras { get; set; }
    public string Pavadinimas { get; set; } = null!;
}
