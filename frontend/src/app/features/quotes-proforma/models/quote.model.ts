import { InvoiceLineItem, CurrencyCode } from '../../invoices/models/invoice.model';

export type QuoteStatus = 'draft' | 'sent' | 'accepted' | 'declined' | 'expired' | 'converted';

export interface Quote {
  id: string;
  quoteNumber: string;
  customerId: string;
  customerName: string;
  customerEmail: string;
  issueDate: string;
  expirationDate: string;
  status: QuoteStatus;
  currency: CurrencyCode;
  lineItems: InvoiceLineItem[];
  subtotal: number;
  taxTotal: number;
  discountTotal: number;
  grandTotal: number;
  notes?: string;
  terms?: string;
  convertedInvoiceId?: string;
  createdAt: string;
}
