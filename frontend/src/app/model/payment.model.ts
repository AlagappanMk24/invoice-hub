import { PaymentMethod } from '../features/invoices/models/invoice.model';

export interface PaymentRecord {
  id: string;
  invoiceId: string;
  invoiceNumber: string;
  customerId: string;
  customerName: string;
  amount: number;
  paymentDate: string;
  paymentMethod: PaymentMethod;
  referenceNumber?: string;
  notes?: string;
  status: 'completed' | 'pending' | 'failed' | 'refunded';
}
