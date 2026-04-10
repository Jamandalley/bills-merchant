using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Application.Abstractions.Repositories;

public interface IWebhookDeliveryRepository : IGenericRepository<WebhookDelivery>
{
    Task<List<WebhookDelivery>> GetFilteredAsync(WebhookDeliveryFilterRequest filter, CancellationToken ct);
}
