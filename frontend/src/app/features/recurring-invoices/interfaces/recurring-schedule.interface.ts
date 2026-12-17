import { Invoice } from '../../invoices/interfaces/invoice.interface';

export type RecurringFrequency = 'weekly' | 'monthly' | 'quarterly' | 'annually';

export interface RecurringSchedule {
  id: string;
  scheduleCode: string;
  scheduleName: string;
  customerId: string;
  customerName: string;
  frequency: RecurringFrequency;
  startDate: string;
  endDate?: string;
  nextRunDate: string;
  lastRunDate?: string;
  status: 'active' | 'paused' | 'completed' | 'cancelled';
  templateInvoice: Partial<Invoice>;
  autoSendEmail: boolean;
  timesGenerated: number;
  amountPerPeriod: number;
}
