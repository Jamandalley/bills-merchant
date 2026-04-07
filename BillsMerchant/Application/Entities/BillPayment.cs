using System.Text.Json;
using BillsMerchant.Contracts.Enums;

namespace BillsMerchant.Application.Entities;

public class BillPayment
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid BillerId { get; set; }
    public Guid CustomerId { get; set; }
    public string Reference { get; set; } = default!;    // your system ref
    public string? ProviderRef { get; set; }              // upstream provider ref
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "NGN";
    public decimal Fee { get; set; }
    public TransactionStatus Status { get; set; }
    public PaymentChannel Channel { get; set; }
    public JsonDocument? Metadata { get; set; }           // flexible extra data
    public DateTime InitiatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    // Navigation
    public Tenant Tenant { get; set; } = default!;
    public Biller Biller { get; set; } = default!;
    public Customer Customer { get; set; } = default!;
    public ICollection<TransactionEvent> Events { get; set; } = [];
    public ICollection<WebhookDelivery> WebhookDeliveries { get; set; } = [];
}