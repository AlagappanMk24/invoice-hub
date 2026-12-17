namespace InvoiceHub.Domain.Invoices;

public enum InvoiceStatus { Draft, Sent, Viewed, PartiallyPaid, Paid, Overdue, Void }

public sealed record InvoiceLineItem(Guid Id, string Description, decimal Quantity, decimal UnitPrice, decimal TaxRate,
    decimal Discount, string DiscountType)
{
    public decimal Subtotal => decimal.Round(Quantity * UnitPrice, 2, MidpointRounding.AwayFromZero);

    public decimal DiscountAmount => decimal.Round(DiscountType == "percent" ? Subtotal * Discount / 100m : Discount, 2, MidpointRounding.AwayFromZero);

    public decimal TaxAmount => decimal.Round((Subtotal - DiscountAmount) * TaxRate / 100m, 2, MidpointRounding.AwayFromZero);

    public decimal Total => Subtotal - DiscountAmount + TaxAmount;
}

public sealed class Invoice
{
    private readonly List<InvoiceLineItem> _lineItems;
    public Guid Id { get; private set; }
    public string InvoiceNumber { get; private set; }
    public string CustomerId { get; private set; }
    public string CustomerName { get; private set; }
    public DateOnly IssueDate { get; private set; }
    public DateOnly DueDate { get; private set; }
    public string Currency { get; private set; }
    public InvoiceStatus Status { get; private set; }
    public IReadOnlyList<InvoiceLineItem> LineItems => _lineItems;
    public decimal Subtotal => _lineItems.Sum(line => line.Subtotal);
    public decimal DiscountAmount => _lineItems.Sum(line => line.DiscountAmount);
    public decimal TaxAmount => _lineItems.Sum(line => line.TaxAmount);
    public decimal LateFee { get; private set; }
    public decimal PaidAmount { get; private set; }
    public decimal Total => decimal.Round(Subtotal - DiscountAmount + TaxAmount + LateFee, 2, MidpointRounding.AwayFromZero);
    public decimal BalanceDue => Math.Max(0m, Total - PaidAmount);
    public string? SentTo { get; private set; }
    public DateTime? SentAt { get; private set; }
    public DateTime? ViewedAt { get; private set; }
    public DateTime? VoidedAt { get; private set; }
    public DateTime? LateFeeAppliedAt { get; private set; }
    public int ReminderCount { get; private set; }
    public DateTime? LastReminderAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Invoice(Guid id, string invoiceNumber, string customerId, string customerName, DateOnly issueDate, DateOnly dueDate,
        string currency, IEnumerable<InvoiceLineItem> lines, InvoiceStatus status = InvoiceStatus.Draft)
    {
        Id = id;
        InvoiceNumber = invoiceNumber.Trim();
        CustomerId = customerId;
        CustomerName = customerName.Trim();
        IssueDate = issueDate;
        DueDate = dueDate;
        Currency = currency.Trim().ToUpperInvariant();
        _lineItems = lines.ToList();
        Status = status;
        CreatedAt = UpdatedAt = DateTime.UtcNow;
    }

    public static Invoice CreateDraft(string invoiceNumber, string customerId, string customerName, DateOnly issueDate,
        DateOnly dueDate, string currency, IEnumerable<InvoiceLineItem> lines)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(invoiceNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(customerName);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        ArgumentException.ThrowIfNullOrWhiteSpace(customerId);
        if (dueDate < issueDate) throw new ArgumentException("Invoice due date must not precede its issue date.", nameof(dueDate));
        var lineItems = lines.ToList();
        if (lineItems.Count == 0) throw new ArgumentException("An invoice needs at least one line item.", nameof(lines));
        ValidateLines(lineItems);
        return new Invoice(Guid.NewGuid(), invoiceNumber, customerId, customerName, issueDate, dueDate, currency, lineItems);
    }

    public static Invoice Rehydrate(Guid id, string invoiceNumber, string customerId, string customerName, DateOnly issueDate,
        DateOnly dueDate, string currency, IEnumerable<InvoiceLineItem> lines, InvoiceStatus status, decimal lateFee,
        decimal paidAmount, string? sentTo, DateTime? sentAt, DateTime? viewedAt, DateTime? voidedAt,
        DateTime? lateFeeAppliedAt, int reminderCount, DateTime? lastReminderAt, DateTime createdAt, DateTime updatedAt)
    {
        var invoice = new Invoice(id, invoiceNumber, customerId, customerName, issueDate, dueDate, currency, lines, status)
        {
            LateFee = lateFee, PaidAmount = paidAmount, SentTo = sentTo, SentAt = sentAt, ViewedAt = viewedAt,
            VoidedAt = voidedAt, LateFeeAppliedAt = lateFeeAppliedAt, ReminderCount = reminderCount,
            LastReminderAt = lastReminderAt, CreatedAt = createdAt, UpdatedAt = updatedAt,
        };
        return invoice;
    }

    public void UpdateDraft(string customerName, DateOnly issueDate, DateOnly dueDate, string currency, IEnumerable<InvoiceLineItem> lines)
    {
        EnsureStatus(InvoiceStatus.Draft);
        ArgumentException.ThrowIfNullOrWhiteSpace(customerName);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        if (dueDate < issueDate) throw new ArgumentException("Invoice due date must not precede its issue date.", nameof(dueDate));
        var replacement = lines.ToList();
        if (replacement.Count == 0) throw new ArgumentException("An invoice needs at least one line item.", nameof(lines));
        ValidateLines(replacement);
        CustomerName = customerName.Trim(); IssueDate = issueDate; DueDate = dueDate; Currency = currency.Trim().ToUpperInvariant();
        _lineItems.Clear(); 
        _lineItems.AddRange(replacement); Touch();
    }

    public void SendTo(string email)
    {
        if (Status is InvoiceStatus.Void or InvoiceStatus.Paid) throw new InvalidOperationException("Voided or paid invoices cannot be sent.");
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        SentTo = email.Trim(); SentAt = DateTime.UtcNow; Status = InvoiceStatus.Sent; Touch();
    }

    public void MarkViewed()
    {
        EnsureStatus(InvoiceStatus.Sent, InvoiceStatus.Viewed);
        ViewedAt = DateTime.UtcNow; Status = InvoiceStatus.Viewed; Touch();
    }

    public void Void()
    {
        if (Status is InvoiceStatus.Paid or InvoiceStatus.Void) throw new InvalidOperationException("Paid or already void invoices cannot be voided.");
        Status = InvoiceStatus.Void; VoidedAt = DateTime.UtcNow; Touch();
    }

    public void ApplyLateFee(decimal rate, DateOnly today)
    {
        if (rate is <= 0 or > 100) throw new ArgumentOutOfRangeException(nameof(rate));
        if (Status is InvoiceStatus.Draft or InvoiceStatus.Paid or InvoiceStatus.Void || DueDate >= today)
            throw new InvalidOperationException("A late fee can only be applied to an overdue, unpaid invoice.");
        if (LateFeeAppliedAt.HasValue) throw new InvalidOperationException("A late fee has already been applied.");
        LateFee = decimal.Round(BalanceDue * rate / 100m, 2, MidpointRounding.AwayFromZero);
        LateFeeAppliedAt = DateTime.UtcNow; Touch();
    }

    public void RecordPaymentReminder()
    {
        if (Status is InvoiceStatus.Draft or InvoiceStatus.Paid or InvoiceStatus.Void)
            throw new InvalidOperationException("A payment reminder can only be sent for an outstanding invoice.");
        ReminderCount++;
        LastReminderAt = DateTime.UtcNow;
        Touch();
    }

    public Invoice Duplicate(string newInvoiceNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newInvoiceNumber);
        return new Invoice(Guid.NewGuid(), newInvoiceNumber, CustomerId, CustomerName, DateOnly.FromDateTime(DateTime.UtcNow),
            Max(DueDate, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(30)), Currency, _lineItems.Select(line => line with { Id = Guid.NewGuid() }));
    }

    private void EnsureStatus(params InvoiceStatus[] allowed)
    {
        if (!allowed.Contains(Status)) throw new InvalidOperationException($"Invoice cannot perform this action while {Status}.");
    }

    private void Touch() => UpdatedAt = DateTime.UtcNow;

    private static DateOnly Max(DateOnly left, DateOnly right) => left > right ? left : right;

    private static void ValidateLines(IEnumerable<InvoiceLineItem> lines)
    {
        foreach (var line in lines)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(line.Description);
            if (line.Quantity <= 0 || line.UnitPrice < 0 || line.TaxRate is < 0 or > 100 || line.Discount < 0 ||
                (line.DiscountType == "percent" && line.Discount > 100) || line.DiscountType is not ("fixed" or "percent"))
                throw new ArgumentException("Invoice line quantity, price, tax, or discount is invalid.", nameof(lines));
        }
    }
}