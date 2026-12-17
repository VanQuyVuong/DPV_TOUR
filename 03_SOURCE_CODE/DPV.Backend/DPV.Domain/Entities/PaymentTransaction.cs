namespace DPV.Domain.Entities;

public sealed class PaymentTransaction
{
    public string Id { get; set; } = string.Empty;
    public string BookingId { get; set; } = string.Empty;
    public string TransactionCode { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? PaidAtUtc { get; set; }
    public string? Note { get; set; }
    public string? ProviderReference { get; set; }
    public string? IdempotencyKey { get; set; }
}
