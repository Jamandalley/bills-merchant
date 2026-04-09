using BillsMerchant.Application.Abstractions;
using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Mappings;
using BillsMerchant.Shared.Enums;
using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Infrastructure.Services;

public class InvoiceService(
    IInvoiceRepository invoiceRepository,
    ISubscriptionRepository subscriptionRepository,
    ITenantRepository tenantRepository,
    IUnitOfWork uow) : IInvoiceService
{
    public async Task<Response> CreateAsync(CreateInvoiceRequest request, CancellationToken ct)
    {
        var errors = new List<string>();

        if (request.TenantId == Guid.Empty)
            errors.Add("TenantId is required.");
        if (request.SubscriptionId == Guid.Empty)
            errors.Add("SubscriptionId is required.");
        if (string.IsNullOrWhiteSpace(request.InvoiceRef))
            errors.Add("InvoiceRef is required.");
        if (request.Amount < 0)
            errors.Add("Amount cannot be negative.");
        if (!Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.InvoiceStatus), request.Status))
            errors.Add("Status is invalid.");

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        var tenant = await tenantRepository.GetAsync(request.TenantId, ct);
        if (tenant is null)
            return Response.Fail(ResponseCode.NotFound, ["Invalid tenant Id."]);

        var subscription = await subscriptionRepository.GetAsync(request.SubscriptionId, ct);
        if (subscription is null)
            return Response.Fail(ResponseCode.NotFound, ["Invalid subscription Id."]);
        if (subscription.TenantId != request.TenantId)
            return Response.Fail(ResponseCode.ValidationError, ["Subscription does not belong to the tenant."]);

        var invoiceRef = request.InvoiceRef.Trim();
        if (await invoiceRepository.InvoiceRefExistsAsync(invoiceRef, ct))
            return Response.Fail(ResponseCode.Conflict, ["InvoiceRef already exists."]);

        var invoice = new Invoice
        {
            TenantId = request.TenantId,
            SubscriptionId = request.SubscriptionId,
            InvoiceRef = invoiceRef,
            Amount = request.Amount,
            Status = request.Status,
            DueDate = request.DueDate,
            PaidAt = request.PaidAt
        };

        await uow.ExecuteAsync(async () =>
        {
            await invoiceRepository.AddAsync(invoice, ct);
        }, ct);

        return Response.Ok();
    }

    public async Task<Response<List<InvoiceDto>>> GetAllAsync(InvoiceFilterRequest? filter, CancellationToken ct)
    {
        var items = filter is null
            ? await invoiceRepository.GetAllAsync(ct)
            : await invoiceRepository.GetFilteredAsync(filter, ct);
        return Response<List<InvoiceDto>>.Ok(items.Select(i => i.ToDto()).ToList());
    }

    public async Task<Response<InvoiceDto>> GetAsync(Guid id, CancellationToken ct)
    {
        var item = await invoiceRepository.GetAsync(id, ct);
        return item is null
            ? Response<InvoiceDto>.Fail(ResponseCode.NotFound, ["Invoice not found"])
            : Response<InvoiceDto>.Ok(item.ToDto());
    }

    public async Task<Response> UpdateAsync(UpdateInvoiceRequest request, CancellationToken ct)
    {
        var item = await invoiceRepository.GetAsync(request.Id, ct);
        if (item is null)
            return Response.Fail(ResponseCode.NotFound, ["Invoice not found"]);

        var errors = new List<string>();
        var tenantId = request.TenantId ?? item.TenantId;
        var subscriptionId = request.SubscriptionId ?? item.SubscriptionId;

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

        if (request.SubscriptionId != null)
        {
            if (request.SubscriptionId == Guid.Empty)
                errors.Add("SubscriptionId is invalid.");
            else
            {
                var subscription = await subscriptionRepository.GetAsync(request.SubscriptionId.Value, ct);
                if (subscription is null)
                    errors.Add("Invalid subscription Id.");
                else if (subscription.TenantId != tenantId)
                    errors.Add("Subscription does not belong to the tenant.");
            }
        }
        else if (request.TenantId != null)
        {
            var currentSubscription = await subscriptionRepository.GetAsync(subscriptionId, ct);
            if (currentSubscription != null && currentSubscription.TenantId != tenantId)
                errors.Add("Subscription does not belong to the tenant.");
        }

        if (!string.IsNullOrWhiteSpace(request.InvoiceRef) &&
            await invoiceRepository.InvoiceRefExistsAsync(request.Id, request.InvoiceRef.Trim(), ct))
            errors.Add("InvoiceRef already exists.");

        if (request.Amount != null && request.Amount.Value < 0)
            errors.Add("Amount cannot be negative.");

        if (request.Status != null && !Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.InvoiceStatus), request.Status.Value))
            errors.Add("Status is invalid.");

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        if (request.TenantId != null)
            item.TenantId = request.TenantId.Value;
        if (request.SubscriptionId != null)
            item.SubscriptionId = request.SubscriptionId.Value;
        if (!string.IsNullOrWhiteSpace(request.InvoiceRef))
            item.InvoiceRef = request.InvoiceRef.Trim();
        if (request.Amount != null)
            item.Amount = request.Amount.Value;
        if (request.Status != null)
            item.Status = request.Status.Value;
        if (request.DueDate != null)
            item.DueDate = request.DueDate.Value;
        if (request.PaidAt != null)
            item.PaidAt = request.PaidAt.Value;

        await uow.ExecuteAsync(() =>
        {
            invoiceRepository.Update(item);
            return Task.CompletedTask;
        }, ct);

        return Response.Ok();
    }
}
