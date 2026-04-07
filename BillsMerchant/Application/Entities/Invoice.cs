using BillsMerchant.Contracts.Enums;

namespace BillsMerchant.Application.Entities;

public class Invoice
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid SubscriptionId { get; set; }
    public string InvoiceRef { get; set; } = default!;   // human-readable e.g. INV-2025-0042
    public decimal Amount { get; set; }
    public InvoiceStatus Status { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Tenant Tenant { get; set; } = default!;
    public Subscription Subscription { get; set; } = default!;
}