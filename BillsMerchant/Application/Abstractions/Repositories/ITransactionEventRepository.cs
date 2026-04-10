using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Application.Abstractions.Repositories;

public interface ITransactionEventRepository : IGenericRepository<TransactionEvent>
{
    Task<List<TransactionEvent>> GetFilteredAsync(TransactionEventFilterRequest filter, CancellationToken ct);
}
