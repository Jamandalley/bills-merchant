namespace BillsMerchant.Application.Entities;

public class Plan 
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public decimal MonthlyFee { get; set; }
    public int? TransactionLimit { get; set; }   // null = unlimited
    public int? ApiCallLimit { get; set; }
    public string Features { get; set; } = default;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    public ICollection<Tenant> Tenants { get; set; } = [];
    public ICollection<Subscription> Subscriptions { get; set; } = [];
}