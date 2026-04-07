namespace BillsMerchant.Contracts.Enums;

public class Plan
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public decimal MonthlyFee { get; set; }
    public int? TransactionLimit { get; set; }   // null = unlimited
    public int? ApiCallLimit { get; set; }
    public string[] Features { get; set; } = [];
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<Tenant> Tenants { get; set; } = [];
    public ICollection<Subscription> Subscriptions { get; set; } = [];
}