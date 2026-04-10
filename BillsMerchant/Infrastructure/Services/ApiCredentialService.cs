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
        var errors = await ValidateAsync(
            request.TenantId,
            request.Label,
            request.ApiKey,
            request.SecretHash,
            request.Environment,
            ct);

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        var credential = new ApiCredential
        {
            TenantId = request.TenantId,
            Label = request.Label.Trim(),
            ApiKey = request.ApiKey.Trim(),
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

        var tenantId = request.TenantId ?? item.TenantId;
        var label = request.Label ?? item.Label;
        var apiKey = request.ApiKey ?? item.ApiKey;
        var secretHash = request.SecretHash ?? item.SecretHash;
        var environment = request.Environment ?? item.Environment;

        var errors = await ValidateAsync(
            tenantId,
            label,
            apiKey,
            secretHash,
            environment,
            ct,
            request.Id);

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

    private async Task<List<string>> ValidateAsync(
        Guid tenantId,
        string label,
        string apiKey,
        string secretHash,
        BillsMerchant.Contracts.Enums.EnvType environment,
        CancellationToken ct,
        Guid? excludeId = null)
    {
        var errors = new List<string>();

        if (tenantId == Guid.Empty)
            errors.Add("TenantId is required.");
        if (string.IsNullOrWhiteSpace(label))
            errors.Add("Label is required.");
        if (string.IsNullOrWhiteSpace(apiKey))
            errors.Add("ApiKey is required.");
        if (string.IsNullOrWhiteSpace(secretHash))
            errors.Add("SecretHash is required.");
        if (!Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.EnvType), environment))
            errors.Add("Environment is invalid.");

        if (tenantId != Guid.Empty)
        {
            if (await tenantRepository.GetAsync(tenantId, ct) is null)
                errors.Add("Invalid tenant Id.");
        }

        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            var apiKeyExists = excludeId.HasValue
                ? await apiCredentialRepository.ApiKeyExistsAsync(excludeId.Value, apiKey.Trim(), ct)
                : await apiCredentialRepository.ApiKeyExistsAsync(apiKey.Trim(), ct);
            if (apiKeyExists)
                errors.Add("ApiKey already exists.");
        }

        return errors;
    }
}
