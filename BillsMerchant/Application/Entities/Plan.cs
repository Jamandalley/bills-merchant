namespace BillsMerchant.Application.Entities;

public class Plan 
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public decimal MonthlyFee { get; set; }
    public int TransactionLimit { get; set; } = 0;  // null = unlimited
    public int ApiCallLimit { get; set; } = 0;
    public string Features { get; set; } = default;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now.AddHours(1);

    // Navigation
    public ICollection<Tenant> Tenants { get; set; } = [];
    public ICollection<Subscription> Subscriptions { get; set; } = [];
}