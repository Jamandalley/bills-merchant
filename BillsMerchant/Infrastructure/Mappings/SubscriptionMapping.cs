using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Infrastructure.Mappings;

public static class SubscriptionMapping
{
    public static SubscriptionDto ToDto(this Subscription i) => new(
        i.Id,
        i.TenantId,
        i.PlanId,
        i.Status,
        i.BillingCycle,
        i.StartDate,
        i.RenewalDate,
        i.TrialEndsAt,
        i.CancelledAt);
}
