namespace RefactorTest.Core.Models;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int MerchantId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string Description { get; set; } = string.Empty;
}
