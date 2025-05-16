namespace beveikE_backend.DTO;

public class KomentarasDTO
{
    public string Tekstas { get; set; } = string.Empty;
    public int UserId { get; set; }
}
public class getCommentsDTO
{
    public int Id { get; set; }
    public string Tekstas { get; set; } = string.Empty;
    public string Vartotojas { get; set; } = string.Empty;

}