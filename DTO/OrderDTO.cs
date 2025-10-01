namespace beveikE_backend.DTO;

public class CreateOrderDTO
{
    public int BookId { get; set; }
    public int ClientId { get; set; }
}
public class OrderIdDTO
{
    public int OrderId { get; set; }
    public int UserId { get; set; }
}
public class ReturnOrderDTO
{
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public int BookcaseId { get; set; }
}
public class PaymentRequest
{
    public int Amount { get; set; } // Amount in cents
    public int userid { get; set; }
}