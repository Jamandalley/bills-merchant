using System.Text.Json;
using BillsMerchant.Application.Entities;

namespace BillsMerchant.Contracts.Enums;

public enum TenantStatus { Active, Suspended, Inactive }
public enum UserRole { Owner, Admin, Developer, Viewer }
public enum EnvType { Live, Sandbox }
public enum SubscriptionStatus { Trialing, Active, PastDue, Cancelled, Expired }
public enum BillingCycle { Monthly, Annually }
public enum InvoiceStatus { Draft, Sent, Paid, Overdue, Void }
public enum TransactionStatus { Pending, Processing, Successful, Failed, Reversed }
public enum PaymentChannel { Api, Dashboard, Ussd, Mobile }
public enum BillerCategory { Electricity, Water, CableTV, Internet, Insurance, Tax, Other }

public class TransactionEvent
{
    public Guid Id { get; set; }
    public Guid BillPaymentId { get; set; }
    public string EventType { get; set; } = default!;    // e.g. "payment.initiated"
    public TransactionStatus? OldStatus { get; set; }
    public TransactionStatus NewStatus { get; set; }
    public string Source { get; set; } = default!;       // e.g. "system", "webhook", "user"
    public JsonDocument? Payload { get; set; }
    public DateTime OccurredAt { get; set; }

    // Navigation
    public BillPayment BillPayment { get; set; } = default!;
}


// ─── Customers & Audit ───────────────────────────────────────────────

public class Customer
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string FullName { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string? Email { get; set; }
    public string? ExternalRef { get; set; }    // merchant's own customer ID
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Tenant Tenant { get; set; } = default!;
    public ICollection<BillPayment> Payments { get; set; } = [];
}

public class AuditLog
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid? UserId { get; set; }
    public string Action { get; set; } = default!;       // e.g. "credential.revoked"
    public string Resource { get; set; } = default!;     // e.g. "ApiCredential"
    public string? ResourceId { get; set; }
    public string? IpAddress { get; set; }
    public JsonDocument? Payload { get; set; }
    public DateTime OccurredAt { get; set; }

    // Navigation
    public Tenant Tenant { get; set; } = default!;
    public User? User { get; set; }
}

public class WebhookDelivery
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid? BillPaymentId { get; set; }
    public string EventType { get; set; } = default!;
    public JsonDocument Payload { get; set; } = default!;
    public int? StatusCode { get; set; }
    public int Attempts { get; set; }
    public DateTime? NextRetryAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Tenant Tenant { get; set; } = default!;
    public BillPayment? BillPayment { get; set; }
}