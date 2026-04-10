using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Application.Abstractions.Services;

public interface ITransactionEventService
{
    Task<Response> CreateAsync(CreateTransactionEventRequest request, CancellationToken ct);
    Task<Response<List<TransactionEventDto>>> GetAllAsync(TransactionEventFilterRequest filter, CancellationToken ct);
    Task<Response<TransactionEventDto>> GetAsync(Guid id, CancellationToken ct);
    Task<Response> UpdateAsync(UpdateTransactionEventRequest request, CancellationToken ct);
}
