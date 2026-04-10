

-- ----------------------------
-- PLAN
-- ----------------------------
CREATE TABLE Plans (
                       Id CHAR(36) PRIMARY KEY,
                       Name VARCHAR(150) NOT NULL,
                       MonthlyFee DECIMAL(18,2) NOT NULL,
                       TransactionLimit INT NULL,
                       ApiCallLimit INT NULL,
                       Features TEXT,
                       IsActive BOOLEAN DEFAULT TRUE,
                       CreatedAt DATETIME NOT NULL
);

-- ----------------------------
-- TENANT
-- ----------------------------
CREATE TABLE Tenants (
                         Id CHAR(36) PRIMARY KEY,
                         BusinessName VARCHAR(200) NOT NULL,
                         Slug VARCHAR(150) UNIQUE NOT NULL,
                         Status VARCHAR(50) NOT NULL,
                         PlanId CHAR(36) NOT NULL,
                         ContactEmail VARCHAR(200) NOT NULL,
                         PhoneNumber VARCHAR(50),
                         LogoUrl TEXT,
                         WebhookUrl TEXT,
                         CreatedAt DATETIME NOT NULL,

                         CONSTRAINT FK_Tenant_Plan
                             FOREIGN KEY (PlanId) REFERENCES Plans(Id)
);

CREATE INDEX idx_tenant_plan ON Tenants(PlanId);

-- ----------------------------
-- USER
-- ----------------------------
CREATE TABLE Users (
                       Id CHAR(36) PRIMARY KEY,
                       TenantId CHAR(36) NOT NULL,
                       Email VARCHAR(200) NOT NULL,
                       PasswordHash TEXT NOT NULL,
                       Role VARCHAR(50) NOT NULL,
                       IsActive BOOLEAN DEFAULT TRUE,
                       TwoFactorEnabled BOOLEAN DEFAULT FALSE,
                       RefreshToken TEXT,
                       LastLoginAt DATETIME,
                       CreatedAt DATETIME NOT NULL,

                       CONSTRAINT FK_User_Tenant
                           FOREIGN KEY (TenantId) REFERENCES Tenants(Id)
);

CREATE INDEX idx_user_tenant ON Users(TenantId);
CREATE INDEX idx_user_email ON Users(Email);

-- ----------------------------
-- API CREDENTIALS
-- ----------------------------
CREATE TABLE ApiCredentials (
                                Id CHAR(36) PRIMARY KEY,
                                TenantId CHAR(36) NOT NULL,
                                Label VARCHAR(150) NOT NULL,
                                ApiKey VARCHAR(255) NOT NULL,
                                SecretHash TEXT NOT NULL,
                                Environment VARCHAR(50) NOT NULL,
                                Scopes JSON,
                                IsActive BOOLEAN DEFAULT TRUE,
                                ExpiresAt DATETIME,
                                LastUsedAt DATETIME,
                                CreatedAt DATETIME NOT NULL,

                                CONSTRAINT FK_ApiCredential_Tenant
                                    FOREIGN KEY (TenantId) REFERENCES Tenants(Id)
);

CREATE INDEX idx_api_tenant ON ApiCredentials(TenantId);

-- ----------------------------
-- CUSTOMER
-- ----------------------------
CREATE TABLE Customers (
                           Id CHAR(36) NOT NULL PRIMARY KEY,
                           TenantId CHAR(36) NOT NULL,
                           FullName VARCHAR(200) NOT NULL,
                           PhoneNumber VARCHAR(50) NOT NULL,
                           Email VARCHAR(200) NOT NULL,
                           ExternalRef VARCHAR(150),
                           CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

                           CONSTRAINT FK_Customer_Tenant
                               FOREIGN KEY (TenantId) REFERENCES Tenants(Id)
);

CREATE INDEX idx_customer_tenant ON Customers(TenantId);

-- ----------------------------
-- BILLER
-- ----------------------------
CREATE TABLE Billers (
                         Id CHAR(36) PRIMARY KEY,
                         TenantId CHAR(36) NOT NULL,
                         Name VARCHAR(200) NOT NULL,
                         Category VARCHAR(100) NOT NULL,
                         ProviderCode VARCHAR(100) NOT NULL,
                         IsActive BOOLEAN DEFAULT TRUE,
                         LogoUrl TEXT,
                         CreatedAt DATETIME NOT NULL,

                         CONSTRAINT FK_Biller_Tenant
                             FOREIGN KEY (TenantId) REFERENCES Tenants(Id)
);

CREATE INDEX idx_biller_tenant ON Billers(TenantId);

-- ----------------------------
-- BILL PAYMENTS
-- ----------------------------
CREATE TABLE BillPayments (
                              Id CHAR(36) PRIMARY KEY,
                              TenantId CHAR(36) NOT NULL,
                              BillerId CHAR(36) NOT NULL,
                              CustomerId CHAR(36) NOT NULL,
                              Reference VARCHAR(200) NOT NULL,
                              ProviderRef VARCHAR(200),
                              Amount DECIMAL(18,2) NOT NULL,
                              Currency VARCHAR(10) DEFAULT 'NGN',
                              Fee DECIMAL(18,2) DEFAULT 0,
                              Status VARCHAR(50) NOT NULL,
                              Channel VARCHAR(50) NOT NULL,
                              Metadata JSON,
                              InitiatedAt DATETIME NOT NULL,
                              CompletedAt DATETIME,

                              CONSTRAINT FK_BillPayment_Tenant
                                  FOREIGN KEY (TenantId) REFERENCES Tenants(Id),

                              CONSTRAINT FK_BillPayment_Biller
                                  FOREIGN KEY (BillerId) REFERENCES Billers(Id),

                              CONSTRAINT FK_BillPayment_Customer
                                  FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
);

CREATE INDEX idx_payment_tenant ON BillPayments(TenantId);
CREATE INDEX idx_payment_customer ON BillPayments(CustomerId);

-- ----------------------------
-- TRANSACTION EVENTS
-- ----------------------------
CREATE TABLE TransactionEvents (
                                   Id CHAR(36) PRIMARY KEY,
                                   BillPaymentId CHAR(36) NOT NULL,
                                   EventType VARCHAR(100) NOT NULL,
                                   OldStatus VARCHAR(50),
                                   NewStatus VARCHAR(50) NOT NULL,
                                   Source VARCHAR(100) NOT NULL,
                                   Payload JSON,
                                   OccurredAt DATETIME NOT NULL,

                                   CONSTRAINT FK_Event_Payment
                                       FOREIGN KEY (BillPaymentId) REFERENCES BillPayments(Id)
);

CREATE INDEX idx_event_payment ON TransactionEvents(BillPaymentId);

-- ----------------------------
-- WEBHOOK DELIVERY
-- ----------------------------
CREATE TABLE WebhookDeliveries (
                                   Id CHAR(36) PRIMARY KEY,
                                   TenantId CHAR(36) NOT NULL,
                                   BillPaymentId CHAR(36),
                                   EventType VARCHAR(100) NOT NULL,
                                   Payload JSON NOT NULL,
                                   StatusCode INT,
                                   Attempts INT DEFAULT 0,
                                   NextRetryAt DATETIME,
                                   DeliveredAt DATETIME,
                                   CreatedAt DATETIME NOT NULL,

                                   CONSTRAINT FK_Webhook_Tenant
                                       FOREIGN KEY (TenantId) REFERENCES Tenants(Id),

                                   CONSTRAINT FK_Webhook_Payment
                                       FOREIGN KEY (BillPaymentId) REFERENCES BillPayments(Id)
);

CREATE INDEX idx_webhook_tenant ON WebhookDeliveries(TenantId);

-- ----------------------------
-- SUBSCRIPTION
-- ----------------------------
CREATE TABLE Subscriptions (
                               Id CHAR(36) PRIMARY KEY,
                               TenantId CHAR(36) NOT NULL,
                               PlanId CHAR(36) NOT NULL,
                               Status VARCHAR(50) NOT NULL,
                               BillingCycle VARCHAR(50) NOT NULL,
                               StartDate DATETIME NOT NULL,
                               RenewalDate DATETIME NOT NULL,
                               TrialEndsAt DATETIME,
                               CancelledAt DATETIME,

                               CONSTRAINT FK_Subscription_Tenant
                                   FOREIGN KEY (TenantId) REFERENCES Tenants(Id),

                               CONSTRAINT FK_Subscription_Plan
                                   FOREIGN KEY (PlanId) REFERENCES Plans(Id)
);

CREATE INDEX idx_subscription_tenant ON Subscriptions(TenantId);

-- ----------------------------
-- INVOICE
-- ----------------------------
CREATE TABLE Invoices (
                          Id CHAR(36) PRIMARY KEY,
                          TenantId CHAR(36) NOT NULL,
                          SubscriptionId CHAR(36) NOT NULL,
                          InvoiceRef VARCHAR(150) NOT NULL,
                          Amount DECIMAL(18,2) NOT NULL,
                          Status VARCHAR(50) NOT NULL,
                          DueDate DATETIME NOT NULL,
                          PaidAt DATETIME,
                          CreatedAt DATETIME NOT NULL,

                          CONSTRAINT FK_Invoice_Tenant
                              FOREIGN KEY (TenantId) REFERENCES Tenants(Id),

                          CONSTRAINT FK_Invoice_Subscription
                              FOREIGN KEY (SubscriptionId) REFERENCES Subscriptions(Id)
);

CREATE INDEX idx_invoice_tenant ON Invoices(TenantId);

-- ----------------------------
-- AUDIT LOG
-- ----------------------------
CREATE TABLE AuditLogs (
                           Id CHAR(36) PRIMARY KEY,
                           TenantId CHAR(36) NOT NULL,
                           UserId CHAR(36),
                           Action VARCHAR(150) NOT NULL,
                           Resource VARCHAR(150) NOT NULL,
                           ResourceId VARCHAR(150),
                           IpAddress VARCHAR(50),
                           Payload JSON,
                           OccurredAt DATETIME NOT NULL,

                           CONSTRAINT FK_Audit_Tenant
                               FOREIGN KEY (TenantId) REFERENCES Tenants(Id),

                           CONSTRAINT FK_Audit_User
                               FOREIGN KEY (UserId) REFERENCES Users(Id)
);

CREATE INDEX idx_audit_tenant ON AuditLogs(TenantId);