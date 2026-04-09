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
        var errors = new List<string>();

        if (request.TenantId == Guid.Empty)
            errors.Add("TenantId is required.");
        if (request.BillerId == Guid.Empty)
            errors.Add("BillerId is required.");
        if (request.CustomerId == Guid.Empty)
            errors.Add("CustomerId is required.");
        if (string.IsNullOrWhiteSpace(request.Reference))
            errors.Add("Reference is required.");
        if (request.Amount <= 0)
            errors.Add("Amount must be greater than zero.");
        if (request.Fee < 0)
            errors.Add("Fee cannot be negative.");
        if (string.IsNullOrWhiteSpace(request.Currency))
            errors.Add("Currency is required.");
        if (!Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.TransactionStatus), request.Status))
            errors.Add("Status is invalid.");
        if (!Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.PaymentChannel), request.Channel))
            errors.Add("Channel is invalid.");
        if (request.CompletedAt != null && request.CompletedAt.Value < request.InitiatedAt)
            errors.Add("CompletedAt cannot be earlier than InitiatedAt.");

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        var tenant = await tenantRepository.GetAsync(request.TenantId, ct);
        if (tenant is null)
            return Response.Fail(ResponseCode.NotFound, ["Invalid tenant Id."]);

        var biller = await billerRepository.GetAsync(request.BillerId, ct);
        if (biller is null)
            return Response.Fail(ResponseCode.NotFound, ["Invalid biller Id."]);
        if (biller.TenantId != request.TenantId)
            return Response.Fail(ResponseCode.ValidationError, ["Biller does not belong to the tenant."]);

        var customer = await customerRepository.GetAsync(request.CustomerId, ct);
        if (customer is null)
            return Response.Fail(ResponseCode.NotFound, ["Invalid customer Id."]);
        if (customer.TenantId != request.TenantId)
            return Response.Fail(ResponseCode.ValidationError, ["Customer does not belong to the tenant."]);

        var reference = request.Reference.Trim();
        if (await billPaymentRepository.ReferenceExistsAsync(reference, ct))
            return Response.Fail(ResponseCode.Conflict, ["Reference already exists."]);

        var billPayment = new BillPayment
        {
            TenantId = request.TenantId,
            BillerId = request.BillerId,
            CustomerId = request.CustomerId,
            Reference = reference,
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

        var errors = new List<string>();
        var tenantId = request.TenantId ?? item.TenantId;
        var billerId = request.BillerId ?? item.BillerId;
        var customerId = request.CustomerId ?? item.CustomerId;
        var initiatedAt = request.InitiatedAt ?? item.InitiatedAt;
        var completedAt = request.CompletedAt ?? item.CompletedAt;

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

        var biller = await billerRepository.GetAsync(billerId, ct);
        if (biller is null)
            errors.Add("Invalid biller Id.");
        else if (biller.TenantId != tenantId)
            errors.Add("Biller does not belong to the tenant.");

        var customer = await customerRepository.GetAsync(customerId, ct);
        if (customer is null)
            errors.Add("Invalid customer Id.");
        else if (customer.TenantId != tenantId)
            errors.Add("Customer does not belong to the tenant.");

        if (!string.IsNullOrWhiteSpace(request.Reference) &&
            await billPaymentRepository.ReferenceExistsAsync(request.Id, request.Reference.Trim(), ct))
            errors.Add("Reference already exists.");

        if (request.Amount != null && request.Amount.Value <= 0)
            errors.Add("Amount must be greater than zero.");

        if (request.Fee != null && request.Fee.Value < 0)
            errors.Add("Fee cannot be negative.");

        if (request.Status != null && !Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.TransactionStatus), request.Status.Value))
            errors.Add("Status is invalid.");

        if (request.Channel != null && !Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.PaymentChannel), request.Channel.Value))
            errors.Add("Channel is invalid.");

        if (completedAt != null && completedAt.Value < initiatedAt)
            errors.Add("CompletedAt cannot be earlier than InitiatedAt.");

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
}
