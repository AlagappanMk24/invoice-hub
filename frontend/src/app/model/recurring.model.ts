import { InvoiceLineItem, CurrencyCode } from '../features/invoices/models/invoice.model';

export type Frequency = 'weekly' | 'biweekly' | 'monthly' | 'quarterly' | 'annually';

export interface RecurringSchedule {
  id: string;
  scheduleName: string;
  customerId: string;
  customerName: string;
  frequency: Frequency;
  startDate: string;
  endDate?: string;
  nextRunDate: string;
  lastRunDate?: string;
  status: 'active' | 'paused' | 'completed' | 'cancelled';
  autoSendEmail: boolean;
  autoChargeSavedCard: boolean;
  lineItems: InvoiceLineItem[];
  currency: CurrencyCode;
  totalAmount: number;
  invoicesGeneratedCount: number;
  createdAt: string;
}
