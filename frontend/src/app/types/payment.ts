export type PaymentMethod =
  | 'CreditCard'
  | 'BankTransfer'
  | 'Stripe'
  | 'PayPal'
  | 'Check'
  | 'Cash'
  | 'WireTransfer';

export interface PaymentRecord {
  id: string;
  paymentNumber: string; // e.g. PAY-2026-089
  invoiceId: string;
  invoiceNumber: string;
  customerId: string;
  customerName: string;
  amount: number;
  paymentDate: string;
  paymentMethod: PaymentMethod;
  referenceNumber: string;
  notes?: string;
  recordedBy: string;
  receiptSent: boolean;
  status: 'Completed' | 'Pending' | 'Refunded' | 'Failed';
}
