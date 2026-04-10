using BillsMerchant.Application.Abstractions;
using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Mappings;
using BillsMerchant.Shared.Enums;
using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Infrastructure.Services;

public class UserService(
    IUserRepository userRepository,
    ITenantRepository tenantRepository,
    IUnitOfWork uow) : IUserService
{
    public async Task<Response> CreateAsync(CreateUserRequest request, CancellationToken ct)
    {
        var errors = await ValidateAsync(
            request.TenantId,
            request.Email,
            request.PasswordHash,
            request.Role,
            ct);

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        var user = new User
        {
            TenantId = request.TenantId,
            Email = request.Email.Trim(),
            PasswordHash = request.PasswordHash.Trim(),
            Role = request.Role,
            IsActive = request.IsActive,
            TwoFactorEnabled = request.TwoFactorEnabled,
            RefreshToken = string.IsNullOrWhiteSpace(request.RefreshToken) ? null : request.RefreshToken.Trim()
        };

        await uow.ExecuteAsync(async () =>
        {
            await userRepository.AddAsync(user, ct);
        }, ct);

        return Response.Ok();
    }

    public async Task<Response<List<UserDto>>> GetAllAsync(UserFilterRequest? filter, CancellationToken ct)
    {
        var items = filter is null
            ? await userRepository.GetAllAsync(ct)
            : await userRepository.GetFilteredAsync(filter, ct);
        return Response<List<UserDto>>.Ok(items.Select(i => i.ToDto()).ToList());
    }

    public async Task<Response<UserDto>> GetAsync(Guid id, CancellationToken ct)
    {
        var item = await userRepository.GetAsync(id, ct);
        return item is null
            ? Response<UserDto>.Fail(ResponseCode.NotFound, ["User not found"])
            : Response<UserDto>.Ok(item.ToDto());
    }

    public async Task<Response> UpdateAsync(UpdateUserRequest request, CancellationToken ct)
    {
        var item = await userRepository.GetAsync(request.Id, ct);

        if (item is null)
            return Response.Fail(ResponseCode.NotFound, ["User not found"]);

        var tenantId = request.TenantId ?? item.TenantId;
        var email = request.Email ?? item.Email;
        var passwordHash = request.PasswordHash ?? item.PasswordHash;
        var role = request.Role ?? item.Role;

        var errors = await ValidateAsync(tenantId, email, passwordHash, role, ct,
            request.Id);

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        if (request.TenantId != null)
            item.TenantId = request.TenantId.Value;
        if (!string.IsNullOrWhiteSpace(request.Email))
            item.Email = request.Email.Trim();
        if (!string.IsNullOrWhiteSpace(request.PasswordHash))
            item.PasswordHash = request.PasswordHash.Trim();
        if (request.Role != null)
            item.Role = request.Role.Value;
        if (request.IsActive != null)
            item.IsActive = request.IsActive.Value;
        if (request.TwoFactorEnabled != null)
            item.TwoFactorEnabled = request.TwoFactorEnabled.Value;
        if (request.RefreshToken != null)
            item.RefreshToken = string.IsNullOrWhiteSpace(request.RefreshToken) ? null : request.RefreshToken.Trim();
        if (request.LastLoginAt != null)
            item.LastLoginAt = request.LastLoginAt.Value;

        await uow.ExecuteAsync(() =>
        {
            userRepository.Update(item);
            return Task.CompletedTask;
        }, ct);

        return Response.Ok();
    }

    private async Task<List<string>> ValidateAsync(
        Guid tenantId,
        string email,
        string passwordHash,
        BillsMerchant.Contracts.Enums.UserRole role,
        CancellationToken ct,
        Guid? excludeId = null)
    {
        var errors = new List<string>();

        if (tenantId == Guid.Empty)
            errors.Add("TenantId is required.");
        if (string.IsNullOrWhiteSpace(email))
            errors.Add("Email is required.");
        else if (!System.Net.Mail.MailAddress.TryCreate(email, out _))
            errors.Add("Email is not valid.");
        if (string.IsNullOrWhiteSpace(passwordHash))
            errors.Add("PasswordHash is required.");
        if (!Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.UserRole), role))
            errors.Add("Role is invalid.");

        if (tenantId != Guid.Empty)
        {
            if (await tenantRepository.GetAsync(tenantId, ct) is null)
                errors.Add("Invalid tenant Id.");
        }

        if (!string.IsNullOrWhiteSpace(email))
        {
            var emailExists = excludeId.HasValue
                ? await userRepository.EmailExistsAsync(excludeId.Value, email.Trim(), ct)
                : await userRepository.EmailExistsAsync(email.Trim(), ct);
            if (emailExists)
                errors.Add("Email already exists.");
        }

        return errors;
    }
}
