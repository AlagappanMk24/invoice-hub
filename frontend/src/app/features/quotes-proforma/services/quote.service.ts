import { Injectable } from "@angular/core";
import { BehaviorSubject, Observable, of } from "rxjs";
import { Quote } from '../models/quote.model';

@Injectable({
  providedIn: 'root'
})
export class QuoteService {
  private quotesSubject = new BehaviorSubject<Quote[]>([
    {
      id: 'quote-101',
      quoteNumber: 'QUO-2026-001',
      customerId: 'cust-1',
      customerName: 'GlobalTech Industries',
      customerEmail: 'accounts@globaltech.io',
      issueDate: '2026-08-01',
      expirationDate: '2026-08-31',
      status: 'sent',
      currency: 'USD',
      lineItems: [
        {
          id: 'item-1',
          description: 'Enterprise Software License (Annual)',
          quantity: 1,
          unitPrice: 12500,
          taxRate: 10,
          discount: 500,
          discountType: 'fixed',
          total: 13200
        }
      ],
      subtotal: 12500,
      taxTotal: 1200,
      discountTotal: 500,
      grandTotal: 13200,
      notes: 'Quote valid for 30 days from issue date.',
      terms: 'Net 30 payment terms upon conversion to tax invoice.',
      createdAt: '2026-08-01'
    }
  ]);

  public quotes$: Observable<Quote[]> = this.quotesSubject.asObservable();

  public getQuotes(): Observable<Quote[]> {
    return this.quotes$;
  }

  public convertQuoteToInvoice(quoteId: string): Observable<{ success: boolean; invoiceId: string }> {
    const current = this.quotesSubject.getValue();
    const updated = current.map(q => {
      if (q.id === quoteId) {
        return { ...q, status: 'converted' as const, convertedInvoiceId: `inv-converted-${Date.now()}` };
      }
      return q;
    });
    this.quotesSubject.next(updated);
    return of({ success: true, invoiceId: `inv-converted-${Date.now()}` });
  }
}
