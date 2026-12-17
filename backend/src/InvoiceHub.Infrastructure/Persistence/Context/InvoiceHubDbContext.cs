using InvoiceHub.Domain.Entities.Companies;
using InvoiceHub.Domain.Entities.Customers;
using InvoiceHub.Domain.Entities.Identity;
using InvoiceHub.Domain.Entities.Invoices;
using InvoiceHub.Domain.Entities.Payments;
using InvoiceHub.Domain.Entities.RecurringInvoices;
using InvoiceHub.Domain.Entities.Settings;
using InvoiceHub.Domain.Entities.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace InvoiceHub.Infrastructure.Persistence.Context;
public sealed class InvoiceHubDbContext(DbContextOptions<InvoiceHubDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    #region Identity & Auth
    public DbSet<AuthSessionRecord> AuthSessions => Set<AuthSessionRecord>();
    public DbSet<AuthOAuthStateRecord> AuthOAuthStates => Set<AuthOAuthStateRecord>();
    public DbSet<AuthLoginChallengeRecord> AuthLoginChallenges => Set<AuthLoginChallengeRecord>();
    public DbSet<AuthPasswordResetRecord> AuthPasswordResets => Set<AuthPasswordResetRecord>();

    #endregion

    #region Companies & Customers
    public DbSet<BankDetails> BankDetails => Set<BankDetails>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<CompanyRequest> CompanyRequests => Set<CompanyRequest>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerCommunication> CustomerCommunications => Set<CustomerCommunication>();
    public DbSet<CustomerContact> CustomerContacts => Set<CustomerContact>();
    public DbSet<CustomerDocument> CustomerDocuments => Set<CustomerDocument>();
    public DbSet<CustomerGroup> CustomerGroups => Set<CustomerGroup>();
    public DbSet<CustomerNote> CustomerNotes => Set<CustomerNote>();

    #endregion

    #region Invoices, Recurring Invoices & Payments

    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceAttachment> InvoiceAttachments => Set<InvoiceAttachment>();
    public DbSet<InvoiceAuditLog> InvoiceAuditLogs => Set<InvoiceAuditLog>();
    public DbSet<InvoiceDiscount> InvoiceDiscounts => Set<InvoiceDiscount>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();
    public DbSet<InvoicePayment> InvoicePayments => Set<InvoicePayment>();
    public DbSet<InvoiceSequence> InvoiceSequences => Set<InvoiceSequence>();
    public DbSet<InvoiceSettings> InvoiceSettings => Set<InvoiceSettings>();
    public DbSet<InvoiceTaxDetail> InvoiceTaxDetails => Set<InvoiceTaxDetail>();
    public DbSet<TaxType> TaxTypes => Set<TaxType>();

    public DbSet<Payment> Payments => Set<Payment>();

    public DbSet<RecurringInvoice> RecurringInvoices => Set<RecurringInvoice>();
    public DbSet<RecurringInvoiceAuditLog> RecurringInvoiceAuditLogs => Set<RecurringInvoiceAuditLog>();
    public DbSet<RecurringInvoiceInstance> RecurringInvoiceInstances => Set<RecurringInvoiceInstance>();

    #endregion

    #region Settings & Tasks

    public DbSet<EmailSettings> EmailSettings => Set<EmailSettings>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RoleMenuPermission> RoleMenuPermissions => Set<RoleMenuPermission>();
    public DbSet<TaskAttachment> TaskAttachments => Set<TaskAttachment>();
    public DbSet<TaskAuditLog> TaskAuditLogs => Set<TaskAuditLog>();
    public DbSet<TaskComment> TaskComments => Set<TaskComment>();
    public DbSet<TaskItem> TaskItems => Set<TaskItem>();

    #endregion
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(InvoiceHubDbContext).Assembly);
    }
}