using BillsMerchant.Application.Abstractions;
using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Mappings;
using BillsMerchant.Shared.Enums;
using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Infrastructure.Services;

public class BillPaymentService(
    IBillPaymentRepository billPaymentRepository,
    ITenantRepository tenantRepository,
    IBillerRepository billerRepository,
    ICustomerRepository customerRepository,
    IUnitOfWork uow) : IBillPaymentService
{
    public async Task<Response> CreateAsync(CreateBillPaymentRequest request, CancellationToken ct)
    {
        var errors = await ValidateAsync(
            request.TenantId,
            request.BillerId,
            request.CustomerId,
            request.Reference,
            request.Amount,
            request.Fee,
            request.Currency,
            request.Status,
            request.Channel,
            request.InitiatedAt,
            request.CompletedAt,
            ct);

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        var billPayment = new BillPayment
        {
            TenantId = request.TenantId,
            BillerId = request.BillerId,
            CustomerId = request.CustomerId,
            Reference = request.Reference.Trim(),
            ProviderRef = string.IsNullOrWhiteSpace(request.ProviderRef) ? null : request.ProviderRef.Trim(),
            Amount = request.Amount,
            Currency = request.Currency.Trim(),
            Fee = request.Fee,
            Status = request.Status,
            Channel = request.Channel,
            Metadata = request.Metadata,
            InitiatedAt = request.InitiatedAt,
            CompletedAt = request.CompletedAt
        };

        await uow.ExecuteAsync(async () =>
        {
            await billPaymentRepository.AddAsync(billPayment, ct);
        }, ct);

        return Response.Ok();
    }

    public async Task<Response<List<BillPaymentDto>>> GetAllAsync(BillPaymentFilterRequest? filter, CancellationToken ct)
    {
        var items = filter is null
            ? await billPaymentRepository.GetAllAsync(ct)
            : await billPaymentRepository.GetFilteredAsync(filter, ct);
        return Response<List<BillPaymentDto>>.Ok(items.Select(i => i.ToDto()).ToList());
    }

    public async Task<Response<BillPaymentDto>> GetAsync(Guid id, CancellationToken ct)
    {
        var item = await billPaymentRepository.GetAsync(id, ct);
        return item is null
            ? Response<BillPaymentDto>.Fail(ResponseCode.NotFound, ["Bill payment not found"])
            : Response<BillPaymentDto>.Ok(item.ToDto());
    }

    public async Task<Response> UpdateAsync(UpdateBillPaymentRequest request, CancellationToken ct)
    {
        var item = await billPaymentRepository.GetAsync(request.Id, ct);
        if (item is null)
            return Response.Fail(ResponseCode.NotFound, ["Bill payment not found"]);

        var tenantId = request.TenantId ?? item.TenantId;
        var billerId = request.BillerId ?? item.BillerId;
        var customerId = request.CustomerId ?? item.CustomerId;
        var reference = request.Reference ?? item.Reference;
        var amount = request.Amount ?? item.Amount;
        var fee = request.Fee ?? item.Fee;
        var currency = request.Currency ?? item.Currency;
        var status = request.Status ?? item.Status;
        var channel = request.Channel ?? item.Channel;
        var initiatedAt = request.InitiatedAt ?? item.InitiatedAt;
        var completedAt = request.CompletedAt ?? item.CompletedAt;

        var errors = await ValidateAsync(
            tenantId,
            billerId,
            customerId,
            reference,
            amount,
            fee,
            currency,
            status,
            channel,
            initiatedAt,
            completedAt,
            ct,
            request.Id);

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        if (request.TenantId != null)
            item.TenantId = request.TenantId.Value;
        if (request.BillerId != null)
            item.BillerId = request.BillerId.Value;
        if (request.CustomerId != null)
            item.CustomerId = request.CustomerId.Value;
        if (!string.IsNullOrWhiteSpace(request.Reference))
            item.Reference = request.Reference.Trim();
        if (request.ProviderRef != null)
            item.ProviderRef = string.IsNullOrWhiteSpace(request.ProviderRef) ? null : request.ProviderRef.Trim();
        if (request.Amount != null)
            item.Amount = request.Amount.Value;
        if (!string.IsNullOrWhiteSpace(request.Currency))
            item.Currency = request.Currency.Trim();
        if (request.Fee != null)
            item.Fee = request.Fee.Value;
        if (request.Status != null)
            item.Status = request.Status.Value;
        if (request.Channel != null)
            item.Channel = request.Channel.Value;
        if (request.Metadata != null)
            item.Metadata = request.Metadata;
        if (request.InitiatedAt != null)
            item.InitiatedAt = request.InitiatedAt.Value;
        if (request.CompletedAt != null)
            item.CompletedAt = request.CompletedAt.Value;

        await uow.ExecuteAsync(() =>
        {
            billPaymentRepository.Update(item);
            return Task.CompletedTask;
        }, ct);

        return Response.Ok();
    }

    private async Task<List<string>> ValidateAsync(
        Guid tenantId,
        Guid billerId,
        Guid customerId,
        string reference,
        decimal amount,
        decimal fee,
        string currency,
        BillsMerchant.Contracts.Enums.TransactionStatus status,
        BillsMerchant.Contracts.Enums.PaymentChannel channel,
        DateTime initiatedAt,
        DateTime? completedAt,
        CancellationToken ct,
        Guid? excludeId = null)
    {
        var errors = new List<string>();

        if (tenantId == Guid.Empty)
            errors.Add("TenantId is required.");
        if (billerId == Guid.Empty)
            errors.Add("BillerId is required.");
        if (customerId == Guid.Empty)
            errors.Add("CustomerId is required.");
        if (string.IsNullOrWhiteSpace(reference))
            errors.Add("Reference is required.");
        if (amount <= 0)
            errors.Add("Amount must be greater than zero.");
        if (fee < 0)
            errors.Add("Fee cannot be negative.");
        if (string.IsNullOrWhiteSpace(currency))
            errors.Add("Currency is required.");
        if (!Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.TransactionStatus), status))
            errors.Add("Status is invalid.");
        if (!Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.PaymentChannel), channel))
            errors.Add("Channel is invalid.");
        if (completedAt != null && completedAt.Value < initiatedAt)
            errors.Add("CompletedAt cannot be earlier than InitiatedAt.");

        if (tenantId != Guid.Empty)
        {
            if (await tenantRepository.GetAsync(tenantId, ct) is null)
                errors.Add("Invalid tenant Id.");
        }

        if (billerId != Guid.Empty)
        {
            var biller = await billerRepository.GetAsync(billerId, ct);
            if (biller is null)
                errors.Add("Invalid biller Id.");
            else if (biller.TenantId != tenantId)
                errors.Add("Biller does not belong to the tenant.");
        }

        if (customerId != Guid.Empty)
        {
            var customer = await customerRepository.GetAsync(customerId, ct);
            if (customer is null)
                errors.Add("Invalid customer Id.");
            else if (customer.TenantId != tenantId)
                errors.Add("Customer does not belong to the tenant.");
        }

        if (!string.IsNullOrWhiteSpace(reference))
        {
            var referenceExists = excludeId.HasValue
                ? await billPaymentRepository.ReferenceExistsAsync(excludeId.Value, reference.Trim(), ct)
                : await billPaymentRepository.ReferenceExistsAsync(reference.Trim(), ct);
            if (referenceExists)
                errors.Add("Reference already exists.");
        }

        return errors;
    }
}
