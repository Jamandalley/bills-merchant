using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Application.Abstractions.Repositories;

public interface ISubscriptionRepository : IGenericRepository<Subscription>
{
    Task<List<Subscription>> GetFilteredAsync(SubscriptionFilterRequest filter, CancellationToken ct);
}
