using BillsMerchant.Application.Entities;

namespace BillsMerchant.Contracts.Enums;

public class Biller
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Name { get; set; } = default!;
    public BillerCategory Category { get; set; }
    public string ProviderCode { get; set; } = default!;  // code used by upstream provider
    public bool IsActive { get; set; } = true;
    public string? LogoUrl { get; set; }

    // Navigation
    public Tenant Tenant { get; set; } = default!;
    public ICollection<BillPayment> Payments { get; set; } = [];
}