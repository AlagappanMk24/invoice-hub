// components/invoice-display.component.ts
import {
  Component,
  OnInit,
  OnDestroy,
  signal,
  inject,
  ElementRef,
  ViewChild,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { SendInvoiceDialogComponent } from '../send-invoice-dialog/send-invoice-dialog.component';
import {
  LucideArrowLeft,
  LucidePrinter,
  LucideMail,
  LucideDownload,
  LucideCreditCard,
  LucideEdit,
} from '@lucide/angular';
import { jsPDF } from 'jspdf';
import html2canvas from 'html2canvas';
import { AppState, ngrxStore } from '@app/state/ngrx-store';
import { Invoice } from '@app/features/invoices/interfaces/invoice.interface';

@Component({
  selector: 'app-invoice-display',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    SendInvoiceDialogComponent,
    LucideArrowLeft,
    LucidePrinter,
    LucideMail,
    LucideDownload,
    LucideCreditCard,
    LucideEdit,
  ],
  templateUrl: './invoice-display.component.html',
  styleUrls: ['./invoice-display.component.css'],
})
export class InvoiceDisplayComponent implements OnInit, OnDestroy {
  @ViewChild('invoiceContent') invoiceContent!: ElementRef;

  private router = inject(Router);
  public state = signal<AppState>(ngrxStore.getState());
  private unsubscribe?: () => void;

  public showSendModal = false;
  public showPaymentModal = false;
  public paymentAmount = 0;
  public paymentMethod = 'BankTransfer';
  public paymentRef = '';
  public isA4Mode = signal<boolean>(true);
  public today = new Date();
  public isDownloading = false;

  ngOnInit(): void {
    this.unsubscribe = ngrxStore.subscribe((newState) => {
      this.state.set(newState);
    });
  }

  ngOnDestroy(): void {
    if (this.unsubscribe) {
      this.unsubscribe();
    }
  }

  public isLight(): boolean {
    return this.state().theme === 'light';
  }

  public hasLineItemDiscounts(): boolean {
    return (this.currentInvoice()?.items || []).some(
      (i) => (i.discountPercent || 0) > 0,
    );
  }

  public currentInvoice(): Invoice | null {
    const invoices = this.state().invoices;
    return invoices.length > 0 ? invoices[0] : null;
  }

  public company(): any {
    return this.state().company;
  }

  public isA4SheetMode(): boolean {
    return this.isA4Mode();
  }

  public toggleA4Mode(): void {
    this.isA4Mode.set(!this.isA4Mode());
  }

  public backToInvoices(): void {
    this.router.navigate(['/invoices']);
  }

  public openSendModal(): void {
    this.showSendModal = true;
  }

  public closeSendModal(): void {
    this.showSendModal = false;
  }

  public openPaymentModal(): void {
    const invoice = this.currentInvoice();
    if (invoice) {
      this.paymentAmount = invoice.balanceDue || 0;
      this.showPaymentModal = true;
    }
  }

  public closePaymentModal(): void {
    this.showPaymentModal = false;
    this.paymentRef = '';
  }

  public recordPayment(): void {
    const invoice = this.currentInvoice();
    if (!invoice) return;

    const amt = Number(this.paymentAmount) || invoice.balanceDue || 0;
    if (amt <= 0) return;

    const newPayment = {
      id: `pay-${Date.now()}`,
      paymentNumber: `PAY-2026-${Math.floor(100 + Math.random() * 900)}`,
      invoiceId: invoice.id,
      invoiceNumber: invoice.invoiceNumber,
      customerId: invoice.customerId,
      customerName: invoice.customerName,
      amount: amt,
      paymentDate: new Date().toISOString().slice(0, 10),
      paymentMethod: this.paymentMethod as any,
      referenceNumber:
        this.paymentRef || `REF-${Date.now().toString().slice(-6)}`,
      notes: 'Payment recorded via Invoice Details panel',
      recordedBy: this.state().auth.user?.email || 'admin@apexglobal.com',
      receiptSent: true,
      status: 'Completed' as const,
    };

    ngrxStore.dispatch({
      type: '[Payment] Record Payment',
      payload: newPayment,
    });
    this.closePaymentModal();
  }

  public printInvoice(): void {
    window.print();
  }

  public async downloadPDF(): Promise<void> {
    const invoice = this.currentInvoice();
    if (!invoice) return;

    this.isDownloading = true;

    try {
      const element = this.invoiceContent.nativeElement;

      const clone = element.cloneNode(true) as HTMLElement;
      clone.style.width = '210mm';
      clone.style.padding = '20px';
      clone.style.backgroundColor = 'white';
      clone.style.position = 'fixed';
      clone.style.left = '-9999px';
      clone.style.top = '0';
      clone.style.display = 'flex';
      clone.style.flexDirection = 'column';
      clone.style.minHeight = '297mm';
      document.body.appendChild(clone);

      const canvas = await html2canvas(clone, {
        scale: 2,
        useCORS: true,
        logging: false,
        backgroundColor: '#ffffff',
        width: 210 * 3.78,
        height: 297 * 3.78,
      });

      document.body.removeChild(clone);

      const imgData = canvas.toDataURL('image/png');
      const pdf = new jsPDF({
        orientation: 'portrait',
        unit: 'mm',
        format: 'a4',
      });

      const pdfWidth = 210;
      const pdfHeight = 297;
      const imgWidth = canvas.width;
      const imgHeight = canvas.height;
      const ratio = Math.min(pdfWidth / imgWidth, pdfHeight / imgHeight);
      const imgX = (pdfWidth - imgWidth * ratio) / 2;
      const imgY = (pdfHeight - imgHeight * ratio) / 2;

      pdf.addImage(
        imgData,
        'PNG',
        imgX,
        imgY,
        imgWidth * ratio,
        imgHeight * ratio,
      );
      pdf.save(`Invoice_${invoice.invoiceNumber}.pdf`);
    } catch (error) {
      console.error('Error generating PDF:', error);
    } finally {
      this.isDownloading = false;
    }
  }

  public exportCSV(): void {
    const invoice = this.currentInvoice();
    if (invoice) {
      this.exportInvoicesToCsv([invoice]);
    }
  }

  private exportInvoicesToCsv(invoices: Invoice[]): void {
    if (!invoices || invoices.length === 0) {
      console.warn('No invoices to export');
      return;
    }

    const headers = [
      'Invoice Number',
      'Customer',
      'Email',
      'Issue Date',
      'Due Date',
      'Subtotal',
      'Tax',
      'Total',
      'Paid',
      'Balance',
      'Status',
    ];

    const rows = invoices.map((inv) => [
      inv.invoiceNumber || '',
      inv.customerName || '',
      inv.customerEmail || '',
      inv.issueDate || '',
      inv.dueDate || '',
      (inv.subtotal || 0).toFixed(2),
      (inv.taxTotal || 0).toFixed(2),
      (inv.grandTotal || 0).toFixed(2),
      (inv.amountPaid || 0).toFixed(2),
      (inv.balanceDue || 0).toFixed(2),
      inv.status || '',
    ]);

    const csvContent = [
      headers.join(','),
      ...rows.map((row) => row.join(',')),
    ].join('\n');

    const blob = new Blob([csvContent], { type: 'text/csv' });
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = `invoices_export_${new Date().toISOString().split('T')[0]}.csv`;
    link.click();
    window.URL.revokeObjectURL(url);
  }

  public editInvoice(): void {
    const invoice = this.currentInvoice();
    if (invoice) {
      this.router.navigate(['/invoices/edit', invoice.id]);
    }
  }
}
