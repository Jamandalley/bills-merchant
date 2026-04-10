using System.Text.Json;
using BillsMerchant.Contracts.Enums;

namespace BillsMerchant.Shared.Models;

public record CreateTransactionEventRequest(
    Guid BillPaymentId,
    string EventType,
    TransactionStatus? OldStatus,
    TransactionStatus NewStatus,
    string Source,
    JsonDocument? Payload,
    DateTime OccurredAt);

public record UpdateTransactionEventRequest(
    Guid Id,
    Guid? BillPaymentId,
    string? EventType,
    TransactionStatus? OldStatus,
    TransactionStatus? NewStatus,
    string? Source,
    JsonDocument? Payload,
    DateTime? OccurredAt);

public record TransactionEventDto(
    Guid Id,
    Guid BillPaymentId,
    string EventType,
    TransactionStatus? OldStatus,
    TransactionStatus NewStatus,
    string Source,
    JsonDocument? Payload,
    DateTime OccurredAt);

public record TransactionEventFilterRequest(
    Guid? BillPaymentId,
    string? EventType,
    TransactionStatus? OldStatus,
    TransactionStatus? NewStatus,
    string? Source);
