using BillsMerchant.Contracts.Enums;

namespace BillsMerchant.Application.Entities;

public class Subscription
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid PlanId { get; set; }
    public SubscriptionStatus Status { get; set; }
    public BillingCycle BillingCycle { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime RenewalDate { get; set; }
    public DateTime? TrialEndsAt { get; set; }
    public DateTime? CancelledAt { get; set; }

    // Navigation
    public Tenant Tenant { get; set; } = default!;
    public Plan Plan { get; set; } = default!;
    public ICollection<Invoice> Invoices { get; set; } = [];
}