using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Application.Abstractions.Services;

public interface IPlanService
{
    Task<Response> CreateAsync(CreatePlanRequest request, CancellationToken ct);
    Task<Response<List<PlanDto>>> GetAllAsync(PlanFilterRequest filter, CancellationToken ct);
    Task<Response<PlanDto>> GetAsync(Guid id, CancellationToken ct);
    Task<Response> UpdateAsync(UpdatePlanRequest request, CancellationToken ct);
}