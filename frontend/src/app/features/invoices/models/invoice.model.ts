export type InvoiceStatus = 'draft' | 'pending' | 'partially_paid' | 'paid' | 'overdue' | 'cancelled' | 'refunded';
export type PaymentMethod = 'credit_card' | 'bank_transfer' | 'stripe' | 'paypal' | 'cash' | 'check' | 'crypto';
export type CurrencyCode = 'USD' | 'EUR' | 'GBP' | 'CAD' | 'AUD' | 'JPY' | 'INR';

export interface InvoiceLineItem {
  id: string;
  description: string;
  quantity: number;
  unitPrice: number;
  taxRate: number; // percentage, e.g. 10 = 10%
  discount: number; // fixed dollar amount or percentage
  discountType: 'fixed' | 'percent';
  total: number;
}

export interface Invoice {
  id: string;
  invoiceNumber: string;
  companyId: string;
  companyName: string;
  companyEmail: string;
  companyAddress: string;
  companyTaxId?: string;
  companyLogoUrl?: string;

  customerId: string;
  customerName: string;
  customerEmail: string;
  customerAddress: string;

  issueDate: string; // ISO String YYYY-MM-DD
  dueDate: string;   // ISO String YYYY-MM-DD
  status: InvoiceStatus;
  currency: CurrencyCode;

  lineItems: InvoiceLineItem[];
  items?: any[];

  subtotal: number;
  taxTotal: number;
  discountTotal: number;
  shippingFee: number;
  grandTotal: number;
  amountPaid: number;
  balanceDue: number;

  notes?: string;
  terms?: string;

  createdAt: string;
  updatedAt: string;
  paidAt?: string;
  viewedAt?: string;
}

export interface InvoiceSummary {
  totalInvoiced: number;
  totalCollected: number;
  totalOutstanding: number;
  totalOverdue: number;
  totalDrafts: number;
  paidCount: number;
  pendingCount: number;
  overdueCount: number;
}

export interface InvoiceFilter {
  searchQuery?: string;
  status?: InvoiceStatus | 'all';
  customerId?: string;
  startDate?: string;
  endDate?: string;
  sortBy?: 'issueDate' | 'dueDate' | 'grandTotal' | 'invoiceNumber';
  sortDirection?: 'asc' | 'desc';
}

export interface PaymentRecord {
  id: string;
  invoiceId: string;
  amount: number;
  paymentDate: string;
  paymentMethod: PaymentMethod;
  referenceNumber?: string;
  notes?: string;
}
