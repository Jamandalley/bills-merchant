using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Application.Abstractions.Services;

public interface IAuditLogService
{
    Task<Response> CreateAsync(CreateAuditLogRequest request, CancellationToken ct);
    Task<Response<List<AuditLogDto>>> GetAllAsync(AuditLogFilterRequest filter, CancellationToken ct);
    Task<Response<AuditLogDto>> GetAsync(Guid id, CancellationToken ct);
    Task<Response> UpdateAsync(UpdateAuditLogRequest request, CancellationToken ct);
}
