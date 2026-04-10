using BillsMerchant.Application.Abstractions;
using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Mappings;
using BillsMerchant.Shared.Enums;
using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Infrastructure.Services;

public class SubscriptionService(
    ISubscriptionRepository subscriptionRepository,
    ITenantRepository tenantRepository,
    IPlanRepository planRepository,
    IUnitOfWork uow) : ISubscriptionService
{
    public async Task<Response> CreateAsync(CreateSubscriptionRequest request, CancellationToken ct)
    {
        var errors = await ValidateAsync(
            request.TenantId,
            request.PlanId,
            request.Status,
            request.BillingCycle,
            request.StartDate,
            request.RenewalDate,
            request.TrialEndsAt,
            request.CancelledAt,
            ct);

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        var subscription = new Subscription
        {
            TenantId = request.TenantId,
            PlanId = request.PlanId,
            Status = request.Status,
            BillingCycle = request.BillingCycle,
            StartDate = request.StartDate,
            RenewalDate = request.RenewalDate,
            TrialEndsAt = request.TrialEndsAt,
            CancelledAt = request.CancelledAt
        };

        await uow.ExecuteAsync(async () =>
        {
            await subscriptionRepository.AddAsync(subscription, ct);
        }, ct);

        return Response.Ok();
    }

    public async Task<Response<List<SubscriptionDto>>> GetAllAsync(SubscriptionFilterRequest? filter, CancellationToken ct)
    {
        var items = filter is null
            ? await subscriptionRepository.GetAllAsync(ct)
            : await subscriptionRepository.GetFilteredAsync(filter, ct);
        return Response<List<SubscriptionDto>>.Ok(items.Select(i => i.ToDto()).ToList());
    }

    public async Task<Response<SubscriptionDto>> GetAsync(Guid id, CancellationToken ct)
    {
        var item = await subscriptionRepository.GetAsync(id, ct);
        return item is null
            ? Response<SubscriptionDto>.Fail(ResponseCode.NotFound, ["Subscription not found"])
            : Response<SubscriptionDto>.Ok(item.ToDto());
    }

    public async Task<Response> UpdateAsync(UpdateSubscriptionRequest request, CancellationToken ct)
    {
        var item = await subscriptionRepository.GetAsync(request.Id, ct);

        if (item is null)
            return Response.Fail(ResponseCode.NotFound, ["Subscription not found"]);

        var tenantId = request.TenantId ?? item.TenantId;
        var planId = request.PlanId ?? item.PlanId;
        var status = request.Status ?? item.Status;
        var billingCycle = request.BillingCycle ?? item.BillingCycle;
        var startDate = request.StartDate ?? item.StartDate;
        var renewalDate = request.RenewalDate ?? item.RenewalDate;
        var trialEndsAt = request.TrialEndsAt ?? item.TrialEndsAt;
        var cancelledAt = request.CancelledAt ?? item.CancelledAt;

        var errors = await ValidateAsync(
            tenantId,
            planId,
            status,
            billingCycle,
            startDate,
            renewalDate,
            trialEndsAt,
            cancelledAt,
            ct);

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        if (request.TenantId != null)
            item.TenantId = request.TenantId.Value;
        if (request.PlanId != null)
            item.PlanId = request.PlanId.Value;
        if (request.Status != null)
            item.Status = request.Status.Value;
        if (request.BillingCycle != null)
            item.BillingCycle = request.BillingCycle.Value;
        if (request.StartDate != null)
            item.StartDate = request.StartDate.Value;
        if (request.RenewalDate != null)
            item.RenewalDate = request.RenewalDate.Value;
        if (request.TrialEndsAt != null)
            item.TrialEndsAt = request.TrialEndsAt.Value;
        if (request.CancelledAt != null)
            item.CancelledAt = request.CancelledAt.Value;

        await uow.ExecuteAsync(() =>
        {
            subscriptionRepository.Update(item);
            return Task.CompletedTask;
        }, ct);

        return Response.Ok();
    }

    private async Task<List<string>> ValidateAsync(
        Guid tenantId,
        Guid planId,
        BillsMerchant.Contracts.Enums.SubscriptionStatus status,
        BillsMerchant.Contracts.Enums.BillingCycle billingCycle,
        DateTime startDate,
        DateTime? renewalDate,
        DateTime? trialEndsAt,
        DateTime? cancelledAt,
        CancellationToken ct)
    {
        var errors = new List<string>();

        if (tenantId == Guid.Empty)
            errors.Add("TenantId is required.");
        if (planId == Guid.Empty)
            errors.Add("PlanId is required.");
        if (!Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.SubscriptionStatus), status))
            errors.Add("Status is invalid.");
        if (!Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.BillingCycle), billingCycle))
            errors.Add("BillingCycle is invalid.");
        if (renewalDate < startDate)
            errors.Add("RenewalDate cannot be earlier than StartDate.");
        if (trialEndsAt != null && trialEndsAt.Value < startDate)
            errors.Add("TrialEndsAt cannot be earlier than StartDate.");
        if (cancelledAt != null && cancelledAt.Value < startDate)
            errors.Add("CancelledAt cannot be earlier than StartDate.");

        if (tenantId != Guid.Empty)
        {
            if (await tenantRepository.GetAsync(tenantId, ct) is null)
                errors.Add("Invalid tenant Id.");
        }

        if (planId != Guid.Empty)
        {
            if (await planRepository.GetAsync(planId, ct) is null)
                errors.Add("Invalid plan Id.");
        }

        return errors;
    }
}
