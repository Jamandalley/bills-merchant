using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Shared.Models;

namespace BillsMerchant.Api.Endpoints;

public static class ApiCredentialEndpoint
{
    public static void MapApiCredentialEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/api-credentials").WithTags("ApiCredentials");

        group.MapPost("/", async (
            CreateApiCredentialRequest request,
            IApiCredentialService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });

        group.MapGet("/", async ([AsParameters] ApiCredentialFilterRequest filter,
            IApiCredentialService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAllAsync(filter, ct);
            return Results.Ok(result);
        });

        group.MapGet("/{id}", async (
            Guid id,
            IApiCredentialService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAsync(id, ct);
            return result.Success ? Results.Ok(result) : Results.NotFound(result);
        });

        group.MapPut("/", async (
            UpdateApiCredentialRequest request,
            IApiCredentialService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateAsync(request, ct);
            return result.Success ? Results.Ok(result) : Results.BadRequest(result);
        });
    }
}
