using BillsMerchant.Api.Endpoints;
using BillsMerchant.Application.Abstractions;
using BillsMerchant.Application.Abstractions.Repositories;
using BillsMerchant.Application.Abstractions.Services;
using BillsMerchant.Application.Extensions;
using BillsMerchant.Infrastructure.Persistence.Factory;
using BillsMerchant.Infrastructure.Repositories;
using BillsMerchant.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration["DefaultConnection"];
builder.Services.AddDbContext<MerchantsDbContext>(options =>
    options.UseMySql(connectionString,
        new MySqlServerVersion(new Version(8, 3, 0)),
        mySqlOptions => mySqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5, // Number of retry attempts
            maxRetryDelay: TimeSpan.FromSeconds(30), // Delay between retries
            errorNumbersToAdd: null // List of error codes to add to the default list
        ))
);
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<IBillerRepository, BillerRepository>();
builder.Services.AddScoped<IBillerService, BillerService>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ITenantRepository, TenantRepository>();
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddScoped<IApiCredentialRepository, ApiCredentialRepository>();
builder.Services.AddScoped<IApiCredentialService, ApiCredentialService>();
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IBillPaymentRepository, BillPaymentRepository>();
builder.Services.AddScoped<IBillPaymentService, BillPaymentService>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
builder.Services.AddScoped<ITransactionEventRepository, TransactionEventRepository>();
builder.Services.AddScoped<ITransactionEventService, TransactionEventService>();
builder.Services.AddScoped<IWebhookDeliveryRepository, WebhookDeliveryRepository>();
builder.Services.AddScoped<IWebhookDeliveryService, WebhookDeliveryService>();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCustomSwagger();
builder.Services.MigrateDb(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapPlanEndpoints();
app.MapBillerEndpoints();
app.MapCustomerEndpoints();
app.MapTenantEndpoints();
app.MapUserEndpoints();
app.MapSubscriptionEndpoints();
app.MapApiCredentialEndpoints();
app.MapInvoiceEndpoints();
app.MapBillPaymentEndpoints();
app.MapAuditLogEndpoints();
app.MapTransactionEventEndpoints();
app.MapWebhookDeliveryEndpoints();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
