namespace Aml.Api.Models;

public class Transaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string AccountId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string CounterpartyCountry { get; set; } = "US";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}