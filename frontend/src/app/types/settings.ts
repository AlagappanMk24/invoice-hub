export interface InvoiceSettings {
  invoicePrefix: string; // e.g. "INV-2026-"
  nextInvoiceNumber: number; // e.g. 101
  defaultPaymentTermsDays: number; // e.g. 30
  defaultCurrency: string; // e.g. "USD"
  defaultTaxRateId?: string;
  watermarkText?: string; // e.g. "PAID", "DUPLICATE"
  footerNotes: string;
  lateFeePercentage: number;
  autoSendReminders: boolean;
  reminderDaysBeforeDue: number[];
  reminderDaysAfterDue: number[];
}

export interface EmailTemplate {
  id: string;
  name: string; // "Invoice Delivery", "Payment Reminder", "Overdue Notice", "Payment Receipt"
  subject: string;
  body: string;
  isDefault: boolean;
}

export interface EmailSettings {
  smtpHost: string;
  smtpPort: number;
  senderName: string;
  senderEmail: string;
  enableSsl: boolean;
  templates: EmailTemplate[];
}

export interface AuditLogEntry {
  id: string;
  timestamp: string;
  userEmail: string;
  userRole: string;
  action: string;
  entityType: 'Invoice' | 'Customer' | 'Payment' | 'Setting' | 'Auth' | 'Recurring';
  entityId?: string;
  ipAddress: string;
  details: string;
}
