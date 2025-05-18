namespace beveikE_backend.DTO;
public class BookUpdateDTO
{
    public int Id { get; set; }
    public double Reitingas { get; set; }
    public double Kaina { get; set; }
    public int Statusas { get; set; }
}

public class BookIdDTO
{
    public int Id { get; set; }
}

public class GetBooksRequest
{
    public int Status { get; set; }
}
public class BookRecommendationDTO
{
    public string Title { get; set; }
    public int Score { get; set; }
}