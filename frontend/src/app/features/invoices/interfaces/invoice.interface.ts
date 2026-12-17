export type InvoiceStatus =
  | 'draft'
  | 'sent'
  | 'viewed'
  | 'partially_paid'
  | 'paid'
  | 'overdue'
  | 'cancelled';

export interface Attachment {
  id?: number;
  fileName: string;
  fileUrl: string;
}

export interface InvoiceItem {
  id: string;
  description: string;
  quantity: number;
  unitPrice: number;
  taxRate?: number; // percentage
  taxPercentage?: number;
  taxAmount?: number;
  discountPercent?: number;
  amount: number; // auto-calculated: quantity * unitPrice * (1 - discount/100)
}

export interface Invoice {
  id: string | number;
  invoiceNumber: string; // e.g. INV-2026-001
  poNumber?: string;
  projectDetail?: string;
  type?: string;
  companyId?: string | number;
  companyName: string;
  customerId: string | number;
  customerName: string;
  customerEmail?: string;
  customerAddress?: string;
  customerTaxId?: string;
  status: InvoiceStatus;
  issueDate: string; // YYYY-MM-DD
  dueDate: string; // YYYY-MM-DD
  currency: string; // e.g. USD, EUR, GBP, AUD, CAD, INR
  currencyRate?: number;
  items: InvoiceItem[];
  subtotal: number;
  taxTotal: number;
  discountTotal: number;
  lineItemTaxTotal?: number;
  lineItemDiscountTotal?: number;
  overallDiscountType?: 'percentage' | 'fixed';
  overallDiscountValue?: number;
  overallDiscountAmount?: number;
  overallTaxRate?: number;
  overallTaxAmount?: number;
  shippingFee: number;
  shippingAmount?: number;
  adjustmentAmount?: number;
  adjustmentDescription?: string;
  grandTotal: number;
  amountPaid: number;
  balanceDue: number;
  notes?: string;
  customerNotes?: string;
  internalNotes?: string;
  terms?: string;
  termsAndConditions?: string;
  footerNote?: string;
  paymentMethod?: string;
  paymentMethodAccepted?: string[];
  paymentTerms?: string;
  isRecurring?: boolean;
  recurringScheduleId?: string;
  isAutomated?: boolean;
  invoiceAttachments?: Attachment[];
  createdById?: string;
  createdByEmail?: string;
  createdAt?: string;
  updatedAt?: string;
  viewedAt?: string;
}

export interface InvoiceFilter {
  pageNumber: number;
  pageSize: number;
  search?: string;
  invoiceStatus?: string;
  paymentStatus?: string;
  customerId?: string | number | 'all';
  searchQuery?: string;
  status?: InvoiceStatus | 'all';
  startDate?: string;
  endDate?: string;
  minAmount?: number;
  maxAmount?: number;
  issueDateFrom?: string;
  issueDateTo?: string;
  dueDateFrom?: string;
  dueDateTo?: string;
}
