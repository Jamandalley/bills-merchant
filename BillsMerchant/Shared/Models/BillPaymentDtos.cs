using System.Text.Json;
using BillsMerchant.Contracts.Enums;

namespace BillsMerchant.Shared.Models;

public record CreateBillPaymentRequest(
    Guid TenantId,
    Guid BillerId,
    Guid CustomerId,
    string Reference,
    string? ProviderRef,
    decimal Amount,
    string Currency,
    decimal Fee,
    TransactionStatus Status,
    PaymentChannel Channel,
    JsonDocument? Metadata,
    DateTime InitiatedAt,
    DateTime? CompletedAt);

public record UpdateBillPaymentRequest(
    Guid Id,
    Guid? TenantId,
    Guid? BillerId,
    Guid? CustomerId,
    string? Reference,
    string? ProviderRef,
    decimal? Amount,
    string? Currency,
    decimal? Fee,
    TransactionStatus? Status,
    PaymentChannel? Channel,
    JsonDocument? Metadata,
    DateTime? InitiatedAt,
    DateTime? CompletedAt);

public record BillPaymentDto(
    Guid Id,
    Guid TenantId,
    Guid BillerId,
    Guid CustomerId,
    string Reference,
    string? ProviderRef,
    decimal Amount,
    string Currency,
    decimal Fee,
    TransactionStatus Status,
    PaymentChannel Channel,
    JsonDocument? Metadata,
    DateTime InitiatedAt,
    DateTime? CompletedAt);

public record BillPaymentFilterRequest(
    Guid? TenantId,
    Guid? BillerId,
    Guid? CustomerId,
    string? Reference,
    TransactionStatus? Status,
    PaymentChannel? Channel);
