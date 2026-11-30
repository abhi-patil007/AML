namespace Aml.Worker.Models;

public class AmlAlert
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TransactionId { get; set; }
    public string AccountId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = "OPEN";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}