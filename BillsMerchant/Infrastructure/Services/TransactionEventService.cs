using BillsMerchant.Application.Abstractions;
using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Mappings;
using BillsMerchant.Shared.Enums;
using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Infrastructure.Services;

public class TransactionEventService(
    ITransactionEventRepository transactionEventRepository,
    IBillPaymentRepository billPaymentRepository,
    IUnitOfWork uow) : ITransactionEventService
{
    public async Task<Response> CreateAsync(CreateTransactionEventRequest request, CancellationToken ct)
    {
        var errors = await ValidateAsync(request.BillPaymentId, request.EventType, request.NewStatus, request.Source, ct);
        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        var item = new TransactionEvent
        {
            BillPaymentId = request.BillPaymentId,
            EventType = request.EventType.Trim(),
            OldStatus = request.OldStatus,
            NewStatus = request.NewStatus,
            Source = request.Source.Trim(),
            Payload = request.Payload,
            OccurredAt = request.OccurredAt
        };

        await uow.ExecuteAsync(async () => { await transactionEventRepository.AddAsync(item, ct); }, ct);
        return Response.Ok();
    }

    public async Task<Response<List<TransactionEventDto>>> GetAllAsync(TransactionEventFilterRequest? filter, CancellationToken ct)
    {
        var items = filter is null
            ? (await transactionEventRepository.GetAllAsync(ct)).ToList()
            : await transactionEventRepository.GetFilteredAsync(filter, ct);
        return Response<List<TransactionEventDto>>.Ok(items.Select(x => x.ToDto()).ToList());
    }

    public async Task<Response<TransactionEventDto>> GetAsync(Guid id, CancellationToken ct)
    {
        var item = await transactionEventRepository.GetAsync(id, ct);
        return item is null
            ? Response<TransactionEventDto>.Fail(ResponseCode.NotFound, ["Transaction event not found"])
            : Response<TransactionEventDto>.Ok(item.ToDto());
    }

    public async Task<Response> UpdateAsync(UpdateTransactionEventRequest request, CancellationToken ct)
    {
        var item = await transactionEventRepository.GetAsync(request.Id, ct);
        if (item is null)
            return Response.Fail(ResponseCode.NotFound, ["Transaction event not found"]);

        var billPaymentId = request.BillPaymentId ?? item.BillPaymentId;
        var eventType = request.EventType ?? item.EventType;
        var newStatus = request.NewStatus ?? item.NewStatus;
        var source = request.Source ?? item.Source;

        var errors = await ValidateAsync(billPaymentId, eventType, newStatus, source, ct);
        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        if (request.BillPaymentId != null)
            item.BillPaymentId = request.BillPaymentId.Value;
        if (!string.IsNullOrWhiteSpace(request.EventType))
            item.EventType = request.EventType.Trim();
        item.OldStatus = request.OldStatus;
        if (request.NewStatus != null)
            item.NewStatus = request.NewStatus.Value;
        if (!string.IsNullOrWhiteSpace(request.Source))
            item.Source = request.Source.Trim();
        if (request.Payload != null)
            item.Payload = request.Payload;
        if (request.OccurredAt != null)
            item.OccurredAt = request.OccurredAt.Value;

        await uow.ExecuteAsync(() =>
        {
            transactionEventRepository.Update(item);
            return Task.CompletedTask;
        }, ct);

        return Response.Ok();
    }

    private async Task<List<string>> ValidateAsync(
        Guid billPaymentId,
        string eventType,
        BillsMerchant.Contracts.Enums.TransactionStatus newStatus,
        string source,
        CancellationToken ct)
    {
        var errors = new List<string>();

        if (billPaymentId == Guid.Empty)
            errors.Add("BillPaymentId is required.");
        else if (await billPaymentRepository.GetAsync(billPaymentId, ct) is null)
            errors.Add("Invalid bill payment Id.");

        if (string.IsNullOrWhiteSpace(eventType))
            errors.Add("EventType is required.");

        if (!Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.TransactionStatus), newStatus))
            errors.Add("NewStatus is invalid.");

        if (string.IsNullOrWhiteSpace(source))
            errors.Add("Source is required.");

        return errors;
    }
}
