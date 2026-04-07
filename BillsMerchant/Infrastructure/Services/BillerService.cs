using BillsMerchant.Application.Abstractions;
using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Infrastructure.Services;

public class BillerService(IBillerRepository billerRepository, IUnitOfWork unitOfWork):IBillerService
{
    public Task<Response> CreateAsync(CreateBillerRequest request, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<Response<List<BillerDto>>> GetAllAsync(BillerFilterRequest filter, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<Response<BillerDto>> GetAsync(string id, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<Response> UpdateAsync(UpdateBillerRequest request, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}