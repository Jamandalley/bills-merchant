using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Application.Abstractions.Repositories;

public interface IBillPaymentRepository : IGenericRepository<BillPayment>
{
    Task<List<BillPayment>> GetFilteredAsync(BillPaymentFilterRequest filter, CancellationToken ct);
    Task<bool> ReferenceExistsAsync(string reference, CancellationToken ct);
    Task<bool> ReferenceExistsAsync(Guid excludingId, string reference, CancellationToken ct);
}
