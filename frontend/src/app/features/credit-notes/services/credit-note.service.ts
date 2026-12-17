import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, of } from 'rxjs';
import { CreditNote } from '../models/credit-note.model';

@Injectable({
  providedIn: 'root',
})
export class CreditNoteService {
  private creditNotesSubject = new BehaviorSubject<CreditNote[]>([
    {
      id: 'cn-201',
      creditNoteNumber: 'CN-2026-001',
      invoiceId: 'inv-101',
      invoiceNumber: 'INV-2026-001',
      customerId: 'cust-1',
      customerName: 'GlobalTech Industries',
      issueDate: '2026-08-02',
      status: 'issued',
      currency: 'USD',
      reason: 'pricing_error',
      lineItems: [
        {
          id: 'item-cn-1',
          description: 'Pricing Adjustment Discount',
          quantity: 1,
          unitPrice: 500,
          taxRate: 10,
          discount: 0,
          discountType: 'fixed',
          total: 550,
        },
      ],
      subtotal: 500,
      taxTotal: 50,
      totalCredit: 550,
      amountApplied: 0,
      remainingCredit: 550,
      restockInventory: false,
      notes: 'Applied credit adjustment due to negotiated rate discount.',
      createdAt: '2026-08-02',
    },
  ]);

  public creditNotes$: Observable<CreditNote[]> =
    this.creditNotesSubject.asObservable();

  public getCreditNotes(): Observable<CreditNote[]> {
    return this.creditNotes$;
  }

  public applyCreditToInvoice(
    creditNoteId: string,
    invoiceId: string,
    amount: number,
  ): Observable<boolean> {
    const current = this.creditNotesSubject.getValue();
    const updated = current.map((cn) => {
      if (cn.id === creditNoteId) {
        const newApplied = cn.amountApplied + amount;
        const remaining = Math.max(0, cn.totalCredit - newApplied);
        const newStatus =
          remaining === 0
            ? ('applied' as const)
            : ('partially_applied' as const);
        return {
          ...cn,
          amountApplied: newApplied,
          remainingCredit: remaining,
          status: newStatus,
        };
      }
      return cn;
    });
    this.creditNotesSubject.next(updated);
    return of(true);
  }
}