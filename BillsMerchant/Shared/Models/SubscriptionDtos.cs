using BillsMerchant.Contracts.Enums;

namespace BillsMerchant.Shared.Models;

public record CreateSubscriptionRequest(
    Guid TenantId,
    Guid PlanId,
    SubscriptionStatus Status,
    BillingCycle BillingCycle,
    DateTime StartDate,
    DateTime RenewalDate,
    DateTime? TrialEndsAt,
    DateTime? CancelledAt);

public record UpdateSubscriptionRequest(
    Guid Id,
    Guid? TenantId,
    Guid? PlanId,
    SubscriptionStatus? Status,
    BillingCycle? BillingCycle,
    DateTime? StartDate,
    DateTime? RenewalDate,
    DateTime? TrialEndsAt,
    DateTime? CancelledAt);

public record SubscriptionDto(
    Guid Id,
    Guid TenantId,
    Guid PlanId,
    SubscriptionStatus Status,
    BillingCycle BillingCycle,
    DateTime StartDate,
    DateTime RenewalDate,
    DateTime? TrialEndsAt,
    DateTime? CancelledAt);

public record SubscriptionFilterRequest(
    Guid? TenantId,
    Guid? PlanId,
    SubscriptionStatus? Status,
    BillingCycle? BillingCycle);
