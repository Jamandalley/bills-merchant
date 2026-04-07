namespace BillsMerchant.Application.Entities;

public class Customer
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string FullName { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string? Email { get; set; }
    public string? ExternalRef { get; set; }    // merchant's own customer ID
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Tenant Tenant { get; set; } = default!;
    public ICollection<BillPayment> Payments { get; set; } = [];
}