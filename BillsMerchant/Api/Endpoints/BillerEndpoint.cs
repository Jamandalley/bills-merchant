using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Api.Endpoints;

public static class BillerEndpoint
{
    public static void MapBillerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/billers").WithTags("Billers");
 
        group.MapPost("/", async (
            CreateBillerRequest request,
            IBillerService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });
 
        group.MapGet("/", async ([AsParameters] BillerFilterRequest filter,
            IBillerService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAllAsync(filter, ct);
            return Results.Ok(result);
        });
 
        group.MapGet("/{id}", async (
            Guid id,
            IBillerService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAsync(id, ct);
            return result.Success ? Results.Ok(result) : Results.NotFound(result);
        });
 
        group.MapPut("/", async (
            UpdateBillerRequest request,
            IBillerService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });
 
       
    }
    
}