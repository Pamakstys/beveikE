using System.ComponentModel.DataAnnotations;

public class Zanras
{
    [Key]
    public int id_Zanras { get; set; }
    public string Pavadinimas { get; set; } = null!;
}
