using BillsMerchant.Application.Abstractions;
using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Mappings;
using BillsMerchant.Shared.Enums;
using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Infrastructure.Services;

public class ApiCredentialService(
    IApiCredentialRepository apiCredentialRepository,
    ITenantRepository tenantRepository,
    IUnitOfWork uow) : IApiCredentialService
{
    public async Task<Response> CreateAsync(CreateApiCredentialRequest request, CancellationToken ct)
    {
        var errors = new List<string>();

        if (request.TenantId == Guid.Empty)
            errors.Add("TenantId is required.");
        if (string.IsNullOrWhiteSpace(request.Label))
            errors.Add("Label is required.");
        if (string.IsNullOrWhiteSpace(request.ApiKey))
            errors.Add("ApiKey is required.");
        if (string.IsNullOrWhiteSpace(request.SecretHash))
            errors.Add("SecretHash is required.");
        if (!Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.EnvType), request.Environment))
            errors.Add("Environment is invalid.");

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        var tenant = await tenantRepository.GetAsync(request.TenantId, ct);
        if (tenant is null)
            return Response.Fail(ResponseCode.NotFound, ["Invalid tenant Id."]);

        var apiKey = request.ApiKey.Trim();
        if (await apiCredentialRepository.ApiKeyExistsAsync(apiKey, ct))
            return Response.Fail(ResponseCode.Conflict, ["ApiKey already exists."]);

        var credential = new ApiCredential
        {
            TenantId = request.TenantId,
            Label = request.Label.Trim(),
            ApiKey = apiKey,
            SecretHash = request.SecretHash.Trim(),
            Environment = request.Environment,
            Scopes = request.Scopes ?? [],
            IsActive = request.IsActive,
            ExpiresAt = request.ExpiresAt,
            LastUsedAt = request.LastUsedAt
        };

        await uow.ExecuteAsync(async () =>
        {
            await apiCredentialRepository.AddAsync(credential, ct);
        }, ct);

        return Response.Ok();
    }

    public async Task<Response<List<ApiCredentialDto>>> GetAllAsync(ApiCredentialFilterRequest? filter, CancellationToken ct)
    {
        var items = filter is null
            ? await apiCredentialRepository.GetAllAsync(ct)
            : await apiCredentialRepository.GetFilteredAsync(filter, ct);
        return Response<List<ApiCredentialDto>>.Ok(items.Select(i => i.ToDto()).ToList());
    }

    public async Task<Response<ApiCredentialDto>> GetAsync(Guid id, CancellationToken ct)
    {
        var item = await apiCredentialRepository.GetAsync(id, ct);
        return item is null
            ? Response<ApiCredentialDto>.Fail(ResponseCode.NotFound, ["Api credential not found"])
            : Response<ApiCredentialDto>.Ok(item.ToDto());
    }

    public async Task<Response> UpdateAsync(UpdateApiCredentialRequest request, CancellationToken ct)
    {
        var item = await apiCredentialRepository.GetAsync(request.Id, ct);
        if (item is null)
            return Response.Fail(ResponseCode.NotFound, ["Api credential not found"]);

        var errors = new List<string>();

        if (request.TenantId != null)
        {
            if (request.TenantId == Guid.Empty)
                errors.Add("TenantId is invalid.");
            else
            {
                var tenant = await tenantRepository.GetAsync(request.TenantId.Value, ct);
                if (tenant is null)
                    errors.Add("Invalid tenant Id.");
            }
        }

        if (request.Environment != null && !Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.EnvType), request.Environment.Value))
            errors.Add("Environment is invalid.");

        if (!string.IsNullOrWhiteSpace(request.ApiKey) &&
            await apiCredentialRepository.ApiKeyExistsAsync(request.Id, request.ApiKey.Trim(), ct))
            errors.Add("ApiKey already exists.");

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        if (request.TenantId != null)
            item.TenantId = request.TenantId.Value;
        if (!string.IsNullOrWhiteSpace(request.Label))
            item.Label = request.Label.Trim();
        if (!string.IsNullOrWhiteSpace(request.ApiKey))
            item.ApiKey = request.ApiKey.Trim();
        if (!string.IsNullOrWhiteSpace(request.SecretHash))
            item.SecretHash = request.SecretHash.Trim();
        if (request.Environment != null)
            item.Environment = request.Environment.Value;
        if (request.Scopes != null)
            item.Scopes = request.Scopes;
        if (request.IsActive != null)
            item.IsActive = request.IsActive.Value;
        if (request.ExpiresAt != null)
            item.ExpiresAt = request.ExpiresAt;
        if (request.LastUsedAt != null)
            item.LastUsedAt = request.LastUsedAt;

        await uow.ExecuteAsync(() =>
        {
            apiCredentialRepository.Update(item);
            return Task.CompletedTask;
        }, ct);

        return Response.Ok();
    }
}
