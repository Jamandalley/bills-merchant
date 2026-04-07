namespace BillsMerchant.Shared.Models;

public record CreatePlanRequest(
    string Name, 
    decimal MonthlyFee,
    int TransactionLimit,
    int ApiCallLimit,
    string Features);

public record UpdatePlanRequest(
    Guid Id,
    string? Name,
    decimal? MonthlyFee,
    int? TransactionLimit,
    int? ApiCallLimit,
    string? Features
);
    
    public record PlanDto(
        Guid Id,
        string Name,
        decimal MonthlyFee,
        int? TransactionLimit,
        int? ApiCallLimit,
        string? Features
    );
    
    public record PlanFilterRequest(
        string? Name, 
        string? Features);