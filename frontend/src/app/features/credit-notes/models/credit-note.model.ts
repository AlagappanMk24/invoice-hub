import {
  CurrencyCode,
  InvoiceLineItem,
} from '../../invoices/models/invoice.model';

export type CreditNoteStatus =
  | 'draft'
  | 'issued'
  | 'applied'
  | 'partially_applied'
  | 'refunded'
  | 'void';

export interface CreditNote {
  id: string;
  creditNoteNumber: string;
  invoiceId?: string;
  invoiceNumber?: string;
  customerId: string;
  customerName: string;
  issueDate: string;
  status: CreditNoteStatus;
  currency: CurrencyCode;
  reason: 'return' | 'pricing_error' | 'goodwill' | 'cancellation' | 'other';
  lineItems: InvoiceLineItem[];
  subtotal: number;
  taxTotal: number;
  totalCredit: number;
  amountApplied: number;
  remainingCredit: number;
  restockInventory: boolean;
  notes?: string;
  createdAt: string;
}