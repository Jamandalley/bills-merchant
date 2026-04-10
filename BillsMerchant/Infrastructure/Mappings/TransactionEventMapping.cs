using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Infrastructure.Mappings;

public static class TransactionEventMapping
{
    public static TransactionEventDto ToDto(this TransactionEvent item) => new(
        item.Id,
        item.BillPaymentId,
        item.EventType,
        item.OldStatus,
        item.NewStatus,
        item.Source,
        item.Payload,
        item.OccurredAt);
}
