import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, of } from 'rxjs';
import { map } from 'rxjs/operators';
import { InvoiceSummary } from '../models/invoice.model';

@Injectable({
  providedIn: 'root',
})
export class InvoiceService {
  private invoicesSubject = new BehaviorSubject<any[]>([]);
  public invoices$: Observable<any[]> = this.invoicesSubject.asObservable();

  private activeInvoiceSubject = new BehaviorSubject<any | null>(null);
  public activeInvoice$: Observable<any | null> =
    this.activeInvoiceSubject.asObservable();

  private loadingSubject = new BehaviorSubject<boolean>(false);
  public loading$: Observable<boolean> = this.loadingSubject.asObservable();

  constructor() {
    this.loadInitialInvoices();
  }

  private loadInitialInvoices(): void {
    this.loadingSubject.next(true);
    fetch('/api/invoices')
      .then((res) => res.json())
      .then((data) => {
        if (Array.isArray(data)) {
          this.invoicesSubject.next(data);
        }
      })
      .catch((err) =>
        console.error('Failed to load Angular invoices from API:', err),
      )
      .finally(() => this.loadingSubject.next(false));
  }

  public getInvoices(filter?: any): Observable<any[]> {
    return this.invoices$;
  }

  public getPagedInvoices(filter?: any): Observable<any> {
    return this.invoices$.pipe(
      map((invoices) => ({
        items: invoices,
        pagination: {
          pageNumber: 1,
          pageSize: 10,
          totalCount: invoices.length,
          totalPages: 1,
        },
        stats: {
          all: { count: invoices.length, amount: 10000, change: 5 },
          draft: { count: 1, amount: 1000, change: 0 },
          sent: { count: 2, amount: 2000, change: 0 },
          viewed: { count: 1, amount: 1500, change: 0 },
          partiallyPaid: { count: 1, amount: 500, change: 0 },
          paid: { count: 3, amount: 4000, change: 10 },
          overdue: { count: 1, amount: 1000, change: -2 },
          void: { count: 0, amount: 0, change: 0 },
          cancelled: { count: 0, amount: 0, change: 0 },
          refunded: { count: 0, amount: 0, change: 0 },
          pending: { count: 1, amount: 1000, change: 0 },
        },
      })),
    );
  }

  public getInvoiceStats(): Observable<any> {
    return of({
      all: { count: 10, amount: 10000, change: 5 },
      draft: { count: 1, amount: 1000, change: 0 },
      sent: { count: 2, amount: 2000, change: 0 },
      viewed: { count: 1, amount: 1500, change: 0 },
      partiallyPaid: { count: 1, amount: 500, change: 0 },
      paid: { count: 3, amount: 4000, change: 10 },
      overdue: { count: 1, amount: 1000, change: -2 },
      void: { count: 0, amount: 0, change: 0 },
      cancelled: { count: 0, amount: 0, change: 0 },
      refunded: { count: 0, amount: 0, change: 0 },
      pending: { count: 1, amount: 1000, change: 0 },
    });
  }

  public getInvoiceById(id: string | number): Observable<any> {
    return this.invoices$.pipe(
      map((invoices) => {
        const found = invoices.find((inv) => String(inv.id) === String(id));
        if (found) return found;
        return {
          id: id,
          invoiceNumber: `INV-${id}`,
          issueDate: new Date(),
          dueDate: new Date(),
          invoiceStatus: 'Sent',
          paymentStatus: 'Pending',
          type: 'Standard',
          customerId: 1,
          companyId: 1,
          currency: 'USD',
          currencyRate: 1,
          subtotal: 1000,
          discountTotal: 0,
          taxTotal: 100,
          shippingAmount: 0,
          adjustmentAmount: 0,
          totalAmount: 1100,
          amountPaid: 0,
          amountDue: 1100,
          amountRefunded: 0,
          notes: 'Sample invoice',
          isAutomated: false,
          isRecurring: false,
          customer: {
            id: 1,
            name: 'Acme Corp',
            email: 'acme@example.com',
            phoneNumber: '555-1234',
            address: {
              address1: '123 Main St',
              address2: '',
              city: 'Austin',
              state: 'TX',
              country: 'USA',
              zipCode: '78701',
            },
          },
          customerName: 'Acme Corp',
          items: [
            {
              id: 1,
              description: 'Consulting Services',
              quantity: 10,
              unitPrice: 100,
              taxAmount: 100,
              amount: 1000,
            },
          ],
          taxDetails: [],
          discounts: [],
          invoiceAttachments: [],
          createdDate: new Date(),
          createdBy: 'Admin',
        };
      }),
    );
  }

  public selectInvoice(invoice: any | null): void {
    this.activeInvoiceSubject.next(invoice);
  }

  public createInvoice(invoiceData: any): Observable<any> {
    this.loadingSubject.next(true);
    const newInvoice: any = {
      id: invoiceData.id || Date.now(),
      invoiceNumber:
        invoiceData.invoiceNumber ||
        `INV-${Math.floor(1000 + Math.random() * 9000)}`,
      issueDate:
        invoiceData.issueDate || new Date().toISOString().split('T')[0],
      dueDate:
        invoiceData.dueDate ||
        new Date(Date.now() + 30 * 86400000).toISOString().split('T')[0],
      status: invoiceData.status || 'pending',
      currency: invoiceData.currency || 'USD',
      grandTotal: invoiceData.grandTotal || 0,
      totalAmount: invoiceData.totalAmount || invoiceData.grandTotal || 0,
      amountPaid: 0,
      balanceDue: invoiceData.grandTotal || 0,
      amountDue: invoiceData.grandTotal || 0,
      createdAt: new Date().toISOString(),
      updatedAt: new Date().toISOString(),
    };

    const currentList = this.invoicesSubject.getValue();
    this.invoicesSubject.next([newInvoice, ...currentList]);
    this.loadingSubject.next(false);
    return of(newInvoice);
  }

  public updateInvoice(invoiceData: any): Observable<any> {
    const current = this.invoicesSubject.getValue();
    let updatedInv: any = null;
    const updatedList = current.map((inv) => {
      if (String(inv.id) === String(invoiceData.id)) {
        updatedInv = {
          ...inv,
          ...invoiceData,
          updatedAt: new Date().toISOString(),
        };
        return updatedInv;
      }
      return inv;
    });
    this.invoicesSubject.next(updatedList);
    return of(updatedInv || invoiceData);
  }

  public updateInvoiceStatus(
    id: string | number,
    statusObj: any,
  ): Observable<any> {
    const current = this.invoicesSubject.getValue();
    let updated: any = null;
    const updatedList = current.map((inv) => {
      if (String(inv.id) === String(id)) {
        const newStatus =
          typeof statusObj === 'string'
            ? statusObj
            : statusObj.invoiceStatus || statusObj.status;
        updated = {
          ...inv,
          invoiceStatus: newStatus,
          status: newStatus,
          updatedAt: new Date().toISOString(),
        };
        return updated;
      }
      return inv;
    });
    this.invoicesSubject.next(updatedList);
    return of(
      updated || {
        id,
        invoiceStatus:
          typeof statusObj === 'string' ? statusObj : statusObj.invoiceStatus,
      },
    );
  }

  public duplicateInvoice(id: string | number): Observable<any> {
    const current = this.invoicesSubject.getValue();
    const inv = current.find((i) => String(i.id) === String(id));
    const dup = {
      ...(inv || {}),
      id: Date.now(),
      invoiceNumber: `INV-DUP-${Math.floor(1000 + Math.random() * 9000)}`,
      createdAt: new Date().toISOString(),
    };
    this.invoicesSubject.next([dup, ...current]);
    return of(dup);
  }

  public deleteInvoice(id: string | number): Observable<boolean> {
    const current = this.invoicesSubject.getValue();
    const updated = current.filter((inv) => String(inv.id) !== String(id));
    this.invoicesSubject.next(updated);
    return of(true);
  }

  public downloadInvoicePdf(id: string | number): Observable<Blob> {
    return of(new Blob(['Sample PDF Content'], { type: 'application/pdf' }));
  }

  public exportInvoicesExcel(filter?: any): Observable<Blob> {
    return of(
      new Blob(['Sample Excel Content'], { type: 'application/vnd.ms-excel' }),
    );
  }

  public exportInvoicesPdf(filter?: any): Observable<Blob> {
    return of(new Blob(['Sample PDF Content'], { type: 'application/pdf' }));
  }

  public getTaxTypes(): Observable<any[]> {
    return of([
      { id: 1, name: 'Standard Sales Tax', rate: 8.25 },
      { id: 2, name: 'VAT Standard Rate', rate: 20.0 },
      { id: 3, name: 'Zero Rated Tax', rate: 0.0 },
    ]);
  }

  public getAllCompanies(): Observable<any[]> {
    return of([
      {
        id: 1,
        name: 'Apex Global Solutions Inc.',
        email: 'billing@apexglobal.com',
      },
      { id: 2, name: 'Apex Technology Corp', email: 'finance@apextech.com' },
    ]);
  }

  public getNextInvoiceNumber(): Observable<string> {
    return of(`INV-2026-${Math.floor(100000 + Math.random() * 900000)}`);
  }

  public deleteAttachment(
    idOrInvoiceId: any,
    attachmentId?: any,
  ): Observable<boolean> {
    return of(true);
  }

  public sendInvoice(id: string | number, emailData: any): Observable<boolean> {
    return of(true);
  }

  public calculateSummary(): Observable<InvoiceSummary> {
    return this.invoices$.pipe(
      map((invoices) => {
        let totalInvoiced = 0;
        let totalCollected = 0;
        let totalOutstanding = 0;
        let totalOverdue = 0;
        let totalDrafts = 0;
        let paidCount = 0;
        let pendingCount = 0;
        let overdueCount = 0;

        invoices.forEach((inv) => {
          const grandTotal = inv.grandTotal || inv.totalAmount || 0;
          const amountPaid = inv.amountPaid || 0;
          const balanceDue =
            inv.balanceDue || inv.amountDue || grandTotal - amountPaid;

          totalInvoiced += grandTotal;
          totalCollected += amountPaid;
          totalOutstanding += balanceDue;

          const status = inv.status || inv.invoiceStatus;
          if (status === 'paid' || status === 'Paid') paidCount++;
          if (
            status === 'pending' ||
            status === 'Sent' ||
            status === 'partially_paid'
          )
            pendingCount++;
          if (status === 'overdue' || status === 'Overdue') {
            overdueCount++;
            totalOverdue += balanceDue;
          }
          if (status === 'draft' || status === 'Draft') totalDrafts++;
        });

        return {
          totalInvoiced,
          totalCollected,
          totalOutstanding,
          totalOverdue,
          totalDrafts,
          paidCount,
          pendingCount,
          overdueCount,
        };
      }),
    );
  }
}
