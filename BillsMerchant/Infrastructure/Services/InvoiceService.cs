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
        var errors = await ValidateAsync(
            request.TenantId,
            request.SubscriptionId,
            request.InvoiceRef,
            request.Amount,
            request.Status,
            ct);

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        var invoice = new Invoice
        {
            TenantId = request.TenantId,
            SubscriptionId = request.SubscriptionId,
            InvoiceRef = request.InvoiceRef.Trim(),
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

        var tenantId = request.TenantId ?? item.TenantId;
        var subscriptionId = request.SubscriptionId ?? item.SubscriptionId;
        var invoiceRef = request.InvoiceRef ?? item.InvoiceRef;
        var amount = request.Amount ?? item.Amount;
        var status = request.Status ?? item.Status;

        var errors = await ValidateAsync(
            tenantId,
            subscriptionId,
            invoiceRef,
            amount,
            status,
            ct,
            request.Id);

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

    private async Task<List<string>> ValidateAsync(
        Guid tenantId,
        Guid subscriptionId,
        string invoiceRef,
        decimal amount,
        BillsMerchant.Contracts.Enums.InvoiceStatus status,
        CancellationToken ct,
        Guid? excludeId = null)
    {
        var errors = new List<string>();

        if (tenantId == Guid.Empty)
            errors.Add("TenantId is required.");
        if (subscriptionId == Guid.Empty)
            errors.Add("SubscriptionId is required.");
        if (string.IsNullOrWhiteSpace(invoiceRef))
            errors.Add("InvoiceRef is required.");
        if (amount < 0)
            errors.Add("Amount cannot be negative.");
        if (!Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.InvoiceStatus), status))
            errors.Add("Status is invalid.");

        if (tenantId != Guid.Empty)
        {
            if (await tenantRepository.GetAsync(tenantId, ct) is null)
                errors.Add("Invalid tenant Id.");
        }

        if (subscriptionId != Guid.Empty)
        {
            var subscription = await subscriptionRepository.GetAsync(subscriptionId, ct);
            if (subscription is null)
                errors.Add("Invalid subscription Id.");
            else if (subscription.TenantId != tenantId)
                errors.Add("Subscription does not belong to the tenant.");
        }

        if (!string.IsNullOrWhiteSpace(invoiceRef))
        {
            var invoiceRefExists = excludeId.HasValue
                ? await invoiceRepository.InvoiceRefExistsAsync(excludeId.Value, invoiceRef.Trim(), ct)
                : await invoiceRepository.InvoiceRefExistsAsync(invoiceRef.Trim(), ct);
            if (invoiceRefExists)
                errors.Add("InvoiceRef already exists.");
        }

        return errors;
    }
}
