using BillsMerchant.Application.Entities;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Infrastructure.Mappings;

public static class PlanMapping
{
    public static PlanDto ToDto(this Plan i) => new(
        i.Id, 
        i.Name, 
        i.MonthlyFee,
        i.TransactionLimit,
        i.ApiCallLimit,
        i.Features);
    
}