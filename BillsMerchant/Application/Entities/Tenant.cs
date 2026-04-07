using BillsMerchant.Application.Entities;
using BillsMerchant.Contracts.Enums;

namespace BillsMerchant.Application.Entities;

public class Tenant
{
    public Guid Id { get; set; }
    public string BusinessName { get; set; } = default!;
    public string Slug { get; set; } = default!;         // unique subdomain/identifier
    public TenantStatus Status { get; set; }
    public Guid PlanId { get; set; }
    public string ContactEmail { get; set; } = default!;
    public string? PhoneNumber { get; set; }
    public string? LogoUrl { get; set; }
    public string? WebhookUrl { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Plan Plan { get; set; } = default!;
    public ICollection<User> Users { get; set; } = [];
    public ICollection<ApiCredential> ApiCredentials { get; set; } = [];
    public ICollection<Subscription> Subscriptions { get; set; } = [];
    public ICollection<BillPayment> BillPayments { get; set; } = [];
}