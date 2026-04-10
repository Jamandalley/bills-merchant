using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Infrastructure.Mappings;

public static class BillPaymentMapping
{
    public static BillPaymentDto ToDto(this BillPayment i) => new(
        i.Id,
        i.TenantId,
        i.BillerId,
        i.CustomerId,
        i.Reference,
        i.ProviderRef,
        i.Amount,
        i.Currency,
        i.Fee,
        i.Status,
        i.Channel,
        i.Metadata,
        i.InitiatedAt,
        i.CompletedAt);
}
