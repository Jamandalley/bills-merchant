using System.Text.Json;
using BillsMerchant.Application.Abstractions;
using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Mappings;
using BillsMerchant.Shared.Enums;
using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Infrastructure.Services;

public class WebhookDeliveryService(
    IWebhookDeliveryRepository webhookDeliveryRepository,
    ITenantRepository tenantRepository,
    IBillPaymentRepository billPaymentRepository,
    IUnitOfWork uow) : IWebhookDeliveryService
{
    public async Task<Response> CreateAsync(CreateWebhookDeliveryRequest request, CancellationToken ct)
    {
        var errors = await ValidateAsync(
            request.TenantId,
            request.BillPaymentId,
            request.EventType,
            request.Payload,
            request.Attempts,
            request.NextRetryAt,
            request.DeliveredAt,
            request.CreatedAt,
            ct);

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        var item = new WebhookDelivery
        {
            TenantId = request.TenantId,
            BillPaymentId = request.BillPaymentId,
            EventType = request.EventType.Trim(),
            Payload = request.Payload,
            StatusCode = request.StatusCode,
            Attempts = request.Attempts,
            NextRetryAt = request.NextRetryAt,
            DeliveredAt = request.DeliveredAt,
            CreatedAt = request.CreatedAt
        };

        await uow.ExecuteAsync(async () => { await webhookDeliveryRepository.AddAsync(item, ct); }, ct);
        return Response.Ok();
    }

    public async Task<Response<List<WebhookDeliveryDto>>> GetAllAsync(WebhookDeliveryFilterRequest? filter, CancellationToken ct)
    {
        var items = filter is null
            ? (await webhookDeliveryRepository.GetAllAsync(ct)).ToList()
            : await webhookDeliveryRepository.GetFilteredAsync(filter, ct);
        return Response<List<WebhookDeliveryDto>>.Ok(items.Select(x => x.ToDto()).ToList());
    }

    public async Task<Response<WebhookDeliveryDto>> GetAsync(Guid id, CancellationToken ct)
    {
        var item = await webhookDeliveryRepository.GetAsync(id, ct);
        return item is null
            ? Response<WebhookDeliveryDto>.Fail(ResponseCode.NotFound, ["Webhook delivery not found"])
            : Response<WebhookDeliveryDto>.Ok(item.ToDto());
    }

    public async Task<Response> UpdateAsync(UpdateWebhookDeliveryRequest request, CancellationToken ct)
    {
        var item = await webhookDeliveryRepository.GetAsync(request.Id, ct);
        if (item is null)
            return Response.Fail(ResponseCode.NotFound, ["Webhook delivery not found"]);

        var tenantId = request.TenantId ?? item.TenantId;
        var billPaymentId = request.BillPaymentId ?? item.BillPaymentId;
        var eventType = request.EventType ?? item.EventType;
        var payload = request.Payload ?? item.Payload;
        var attempts = request.Attempts ?? item.Attempts;
        var createdAt = request.CreatedAt ?? item.CreatedAt;
        var nextRetryAt = request.NextRetryAt ?? item.NextRetryAt;
        var deliveredAt = request.DeliveredAt ?? item.DeliveredAt;

        var errors = await ValidateAsync(
            tenantId,
            billPaymentId,
            eventType,
            payload,
            attempts,
            nextRetryAt,
            deliveredAt,
            createdAt,
            ct);

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        if (request.TenantId != null)
            item.TenantId = request.TenantId.Value;
        if (request.BillPaymentId != null || item.BillPaymentId != null)
            item.BillPaymentId = request.BillPaymentId;
        if (!string.IsNullOrWhiteSpace(request.EventType))
            item.EventType = request.EventType.Trim();
        if (request.Payload != null)
            item.Payload = request.Payload;
        if (request.StatusCode != null)
            item.StatusCode = request.StatusCode;
        if (request.Attempts != null)
            item.Attempts = request.Attempts.Value;
        if (request.NextRetryAt != null)
            item.NextRetryAt = request.NextRetryAt;
        if (request.DeliveredAt != null)
            item.DeliveredAt = request.DeliveredAt;
        if (request.CreatedAt != null)
            item.CreatedAt = request.CreatedAt.Value;

        await uow.ExecuteAsync(() =>
        {
            webhookDeliveryRepository.Update(item);
            return Task.CompletedTask;
        }, ct);

        return Response.Ok();
    }

    private async Task<List<string>> ValidateAsync(
        Guid tenantId,
        Guid? billPaymentId,
        string eventType,
        JsonDocument? payload,
        int attempts,
        DateTime? nextRetryAt,
        DateTime? deliveredAt,
        DateTime createdAt,
        CancellationToken ct)
    {
        var errors = new List<string>();

        if (tenantId == Guid.Empty)
            errors.Add("TenantId is required.");
        else if (await tenantRepository.GetAsync(tenantId, ct) is null)
            errors.Add("Invalid tenant Id.");

        if (billPaymentId != null)
        {
            if (billPaymentId == Guid.Empty)
            {
                errors.Add("BillPaymentId is invalid.");
            }
            else
            {
                var payment = await billPaymentRepository.GetAsync(billPaymentId.Value, ct);
                if (payment is null)
                    errors.Add("Invalid bill payment Id.");
                else if (payment.TenantId != tenantId)
                    errors.Add("Bill payment does not belong to the tenant.");
            }
        }

        if (string.IsNullOrWhiteSpace(eventType))
            errors.Add("EventType is required.");

        if (payload is null)
            errors.Add("Payload is required.");

        if (attempts < 0)
            errors.Add("Attempts cannot be negative.");

        if (deliveredAt != null && deliveredAt.Value < createdAt)
            errors.Add("DeliveredAt cannot be earlier than CreatedAt.");

        if (nextRetryAt != null && nextRetryAt.Value < createdAt)
            errors.Add("NextRetryAt cannot be earlier than CreatedAt.");

        return errors;
    }
}
