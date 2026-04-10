using BillsMerchant.Application.Abstractions;
using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Application.Entities;
using BillsMerchant.Infrastructure.Mappings;
using BillsMerchant.Shared.Enums;
using BillsMerchant.Shared.Models;
using BillsMerchant.Shared.Models.General;

namespace BillsMerchant.Infrastructure.Services;

public class CustomerService(
    ICustomerRepository customerRepository,
    ITenantRepository tenantRepository,
    IUnitOfWork uow) : ICustomerService
{
        public async Task<Response> CreateAsync(CreateCustomerRequest request, CancellationToken ct)
        {
            var errors = await ValidateAsync(
                request.TenantId,
                request.FullName,
                request.PhoneNumber,
                request.Email,
                ct);

            if (errors.Count > 0)
                return Response.Fail(ResponseCode.ValidationError, errors);

            var customer = new Customer
            {
                TenantId = request.TenantId,
                FullName = request.FullName.Trim(),
                PhoneNumber = request.PhoneNumber.Trim(),
                Email = request.Email.Trim(),
                ExternalRef = request.ExternalRef?.Trim()
            };

            await uow.ExecuteAsync(async () =>
            {
                await customerRepository.AddAsync(customer, ct);
            }, ct);

            return Response.Ok();
        }

        public async Task<Response<List<CustomerDto>>> GetAllAsync(CustomerFilterRequest? filter, CancellationToken ct)
        {
                var items = filter is null
                    ? await customerRepository.GetAllAsync(ct)
                    : await customerRepository.GetFilteredAsync(filter, ct);
                return Response<List<CustomerDto>>.Ok(items.Select(i => i.ToDto()).ToList());
            }
    

        public async Task<Response<CustomerDto>> GetAsync(Guid id, CancellationToken ct)
        {
                var item = await customerRepository.GetAsync(id, ct);
                return item is null
                    ? Response<CustomerDto>.Fail(ResponseCode.NotFound, ["Customer not found"])
                    : Response<CustomerDto>.Ok(item.ToDto());
            
        }

        public async Task<Response> UpdateAsync(UpdateCustomerRequest request, CancellationToken ct)
        {
            var item = await customerRepository.GetAsync(request.Id, ct);

            if (item is null)
                return Response.Fail(ResponseCode.NotFound, ["Customer not found"]);

            var tenantId = request.TenantId ?? item.TenantId;
            var fullName = request.FullName ?? item.FullName;
            var phoneNumber = request.PhoneNumber ?? item.PhoneNumber;
            var email = request.Email ?? item.Email;

            var errors = await ValidateAsync(
                tenantId,
                fullName,
                phoneNumber,
                email,
                ct);

            if (errors.Count > 0)
                return Response.Fail(ResponseCode.ValidationError, errors);

            if (request.TenantId != null)
                item.TenantId = request.TenantId.Value;
            if (!string.IsNullOrEmpty(request.FullName))
                item.FullName = request.FullName;
            if (!string.IsNullOrEmpty(request.PhoneNumber))
                item.PhoneNumber = request.PhoneNumber;
            if (!string.IsNullOrEmpty(request.Email))
                item.Email = request.Email;
            if (!string.IsNullOrEmpty(request.ExternalRef))
                item.ExternalRef = request.ExternalRef;

            await uow.ExecuteAsync(() =>
            {
                customerRepository.Update(item);
                return Task.CompletedTask;
            }, ct);

            return Response.Ok();
        }

        private async Task<List<string>> ValidateAsync(
            Guid tenantId,
            string fullName,
            string phoneNumber,
            string email,
            CancellationToken ct)
        {
            var errors = new List<string>();

            if (tenantId == Guid.Empty)
                errors.Add("TenantId is required.");
            if (string.IsNullOrWhiteSpace(fullName))
                errors.Add("FullName is required.");
            if (string.IsNullOrWhiteSpace(phoneNumber))
                errors.Add("PhoneNumber is required.");
            if (string.IsNullOrWhiteSpace(email))
                errors.Add("Email is required.");
            else if (!System.Net.Mail.MailAddress.TryCreate(email, out _))
                errors.Add("Email is not valid.");

            if (tenantId != Guid.Empty)
            {
                if (await tenantRepository.GetAsync(tenantId, ct) is null)
                    errors.Add("Invalid tenant Id.");
            }

            return errors;
        }
    }

