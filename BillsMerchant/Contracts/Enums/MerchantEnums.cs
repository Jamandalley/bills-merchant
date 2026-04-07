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

