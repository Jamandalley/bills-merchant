using BillsMerchant.Contracts.Enums;

namespace BillsMerchant.Shared.Models;

public record CreateInvoiceRequest(
    Guid TenantId,
    Guid SubscriptionId,
    string InvoiceRef,
    decimal Amount,
    InvoiceStatus Status,
    DateTime DueDate,
    DateTime? PaidAt);

public record UpdateInvoiceRequest(
    Guid Id,
    Guid? TenantId,
    Guid? SubscriptionId,
    string? InvoiceRef,
    decimal? Amount,
    InvoiceStatus? Status,
    DateTime? DueDate,
    DateTime? PaidAt);

public record InvoiceDto(
    Guid Id,
    Guid TenantId,
    Guid SubscriptionId,
    string InvoiceRef,
    decimal Amount,
    InvoiceStatus Status,
    DateTime DueDate,
    DateTime? PaidAt);

public record InvoiceFilterRequest(
    Guid? TenantId,
    Guid? SubscriptionId,
    string? InvoiceRef,
    InvoiceStatus? Status);
