using System.Text.Json;
using BillsMerchant.Application.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BillsMerchant.Infrastructure.Persistence.Factory;

public class MerchantsDbContext : DbContext
{
    public MerchantsDbContext(DbContextOptions<MerchantsDbContext> options) : base(options) {}
    
    public DbSet<Biller> Billers => Set<Biller>();
    public DbSet<BillPayment> BillPayments => Set<BillPayment>();
    public DbSet<ApiCredential> ApiCredentials => Set<ApiCredential>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<TransactionEvent> TransactionEvents => Set<TransactionEvent>();
    public DbSet<User> Users => Set<User>();
    public DbSet<WebhookDelivery> WebhookDeliveries => Set<WebhookDelivery>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var jsonConverter = new ValueConverter<JsonDocument?, string?>(
            v => v == null ? null : v.RootElement.GetRawText(),
            v => v == null ? null : JsonDocument.Parse(v, new JsonDocumentOptions())
        );

        modelBuilder.Entity<BillPayment>()
            .Property(e => e.Metadata)
            .HasConversion(jsonConverter)
            .HasColumnType("json");

        modelBuilder.Entity<TransactionEvent>()
            .Property(e => e.Payload)
            .HasConversion(jsonConverter)
            .HasColumnType("json");

        modelBuilder.Entity<WebhookDelivery>()
            .Property(e => e.Payload)
            .HasConversion(jsonConverter)
            .HasColumnType("json");

        modelBuilder.Entity<AuditLog>()
            .Property(e => e.Payload)
            .HasConversion(jsonConverter)
            .HasColumnType("json");
    }
    
}