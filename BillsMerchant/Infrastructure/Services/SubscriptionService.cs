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
        var errors = new List<string>();

        if (request.TenantId == Guid.Empty)
            errors.Add("TenantId is required.");

        if (request.PlanId == Guid.Empty)
            errors.Add("PlanId is required.");

        if (!Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.SubscriptionStatus), request.Status))
            errors.Add("Status is invalid.");

        if (!Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.BillingCycle), request.BillingCycle))
            errors.Add("BillingCycle is invalid.");

        if (request.RenewalDate < request.StartDate)
            errors.Add("RenewalDate cannot be earlier than StartDate.");

        if (request.TrialEndsAt != null && request.TrialEndsAt.Value < request.StartDate)
            errors.Add("TrialEndsAt cannot be earlier than StartDate.");

        if (request.CancelledAt != null && request.CancelledAt.Value < request.StartDate)
            errors.Add("CancelledAt cannot be earlier than StartDate.");

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        var tenant = await tenantRepository.GetAsync(request.TenantId, ct);
        if (tenant is null)
            return Response.Fail(ResponseCode.NotFound, ["Invalid tenant Id."]);

        var plan = await planRepository.GetAsync(request.PlanId, ct);
        if (plan is null)
            return Response.Fail(ResponseCode.NotFound, ["Invalid plan Id."]);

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

        var errors = new List<string>();

        if (request.TenantId != null)
        {
            if (request.TenantId == Guid.Empty)
                errors.Add("TenantId is invalid.");
            else
            {
                var tenant = await tenantRepository.GetAsync(request.TenantId.Value, ct);
                if (tenant is null)
                    errors.Add("Invalid tenant Id.");
            }
        }

        if (request.PlanId != null)
        {
            if (request.PlanId == Guid.Empty)
                errors.Add("PlanId is invalid.");
            else
            {
                var plan = await planRepository.GetAsync(request.PlanId.Value, ct);
                if (plan is null)
                    errors.Add("Invalid plan Id.");
            }
        }

        if (request.Status != null && !Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.SubscriptionStatus), request.Status.Value))
            errors.Add("Status is invalid.");

        if (request.BillingCycle != null && !Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.BillingCycle), request.BillingCycle.Value))
            errors.Add("BillingCycle is invalid.");

        var startDate = request.StartDate ?? item.StartDate;
        var renewalDate = request.RenewalDate ?? item.RenewalDate;
        var trialEndsAt = request.TrialEndsAt ?? item.TrialEndsAt;
        var cancelledAt = request.CancelledAt ?? item.CancelledAt;

        if (renewalDate < startDate)
            errors.Add("RenewalDate cannot be earlier than StartDate.");

        if (trialEndsAt != null && trialEndsAt.Value < startDate)
            errors.Add("TrialEndsAt cannot be earlier than StartDate.");

        if (cancelledAt != null && cancelledAt.Value < startDate)
            errors.Add("CancelledAt cannot be earlier than StartDate.");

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
}
