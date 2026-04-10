using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Application.Abstractions.Services;

public interface IWebhookDeliveryService
{
    Task<Response> CreateAsync(CreateWebhookDeliveryRequest request, CancellationToken ct);
    Task<Response<List<WebhookDeliveryDto>>> GetAllAsync(WebhookDeliveryFilterRequest filter, CancellationToken ct);
    Task<Response<WebhookDeliveryDto>> GetAsync(Guid id, CancellationToken ct);
    Task<Response> UpdateAsync(UpdateWebhookDeliveryRequest request, CancellationToken ct);
}
