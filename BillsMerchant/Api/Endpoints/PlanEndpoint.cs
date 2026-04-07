using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Api.Endpoints;

public static class PlanEndpoint
{
    public static void MapPlanEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/plans").WithTags("Plans");
 
        group.MapPost("/", async (
            CreatePlanRequest request,
            IPlanService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });
 
        group.MapGet("/", async ([AsParameters] PlanFilterRequest filter,
            IPlanService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAllAsync(filter, ct);
            return Results.Ok(result);
        });
 
        group.MapGet("/{id}", async (
            Guid id,
            IPlanService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAsync(id, ct);
            return result.Success ? Results.Ok(result) : Results.NotFound(result);
        });
 
        group.MapPut("/", async (
            UpdatePlanRequest request,
            IPlanService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });
 
       
    }
}