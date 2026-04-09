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
        var errors = new List<string>();

        if (request.TenantId == Guid.Empty)
            errors.Add("TenantId is required.");

        if (string.IsNullOrWhiteSpace(request.Email))
            errors.Add("Email is required.");
        else if (!System.Net.Mail.MailAddress.TryCreate(request.Email, out _))
            errors.Add("Email is not valid.");

        if (string.IsNullOrWhiteSpace(request.PasswordHash))
            errors.Add("PasswordHash is required.");

        if (!Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.UserRole), request.Role))
            errors.Add("Role is invalid.");

        if (errors.Count > 0)
            return Response.Fail(ResponseCode.ValidationError, errors);

        var tenant = await tenantRepository.GetAsync(request.TenantId, ct);
        if (tenant is null)
            return Response.Fail(ResponseCode.NotFound, ["Invalid tenant Id."]);

        var email = request.Email.Trim();
        if (await userRepository.EmailExistsAsync(email, ct))
            return Response.Fail(ResponseCode.Conflict, ["Email already exists."]);

        var user = new User
        {
            TenantId = request.TenantId,
            Email = email,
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

        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            if (!System.Net.Mail.MailAddress.TryCreate(request.Email, out _))
                errors.Add("Email is not valid.");
            else if (await userRepository.EmailExistsAsync(request.Id, request.Email.Trim(), ct))
                errors.Add("Email already exists.");
        }

        if (request.Role != null && !Enum.IsDefined(typeof(BillsMerchant.Contracts.Enums.UserRole), request.Role.Value))
            errors.Add("Role is invalid.");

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
}
