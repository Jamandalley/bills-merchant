using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Persistence.Factory;

namespace BillsMerchant.Infrastructure.Repositories;

public class BillerRepository(MerchantsDbContext db): GenericRepository<Biller>(db), IBillerRepository
{
    
}