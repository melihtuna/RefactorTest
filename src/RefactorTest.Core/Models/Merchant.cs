namespace RefactorTest.Core.Models;

public class Merchant
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal CommissionRate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime JoinedAt { get; set; }
}
