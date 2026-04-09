using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Application.Abstractions.Services;

public interface ISubscriptionService
{
    Task<Response> CreateAsync(CreateSubscriptionRequest request, CancellationToken ct);
    Task<Response<List<SubscriptionDto>>> GetAllAsync(SubscriptionFilterRequest filter, CancellationToken ct);
    Task<Response<SubscriptionDto>> GetAsync(Guid id, CancellationToken ct);
    Task<Response> UpdateAsync(UpdateSubscriptionRequest request, CancellationToken ct);
}
