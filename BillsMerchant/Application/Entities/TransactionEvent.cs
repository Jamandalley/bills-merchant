using System.Text.Json;
using BillsMerchant.Contracts.Enums;

namespace BillsMerchant.Application.Entities;

public class TransactionEvent
{
    public Guid Id { get; set; }
    public Guid BillPaymentId { get; set; }
    public string EventType { get; set; } = default!;    // e.g. "payment.initiated"
    public TransactionStatus? OldStatus { get; set; }
    public TransactionStatus NewStatus { get; set; }
    public string Source { get; set; } = default!;       // e.g. "system", "webhook", "user"
    public JsonDocument? Payload { get; set; }
    public DateTime OccurredAt { get; set; }

    // Navigation
    public BillPayment BillPayment { get; set; } = default!;
}