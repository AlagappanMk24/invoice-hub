export type RecurringScheduleStatus = 'active' | 'paused' | 'completed' | 'cancelled';

export interface RecurringSchedule {
  id: string;
  customerId: string;
  customerName: string;
  invoiceNumber: string;
  frequency: 'weekly' | 'monthly' | 'quarterly' | 'annually';
  amount: number;
  nextInvoiceDate: string;
  status: RecurringScheduleStatus;
}
