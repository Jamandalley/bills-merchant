using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Application.Abstractions.Repositories;

public interface IPlanRepository : IGenericRepository<Plan>
{
    Task<List<Plan>> GetFilteredAsync(PlanFilterRequest filter, CancellationToken ct);
    Task<bool> NameExistsAsync(string name, CancellationToken ct);
}
