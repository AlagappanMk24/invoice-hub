// components/send-invoice-dialog.component.ts
import {
  Component,
  Input,
  Output,
  EventEmitter,
  OnInit,
  OnDestroy,
  signal,
  inject,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AppState, ngrxStore } from '../../../../state/ngrx-store';
import { Invoice } from '../../interfaces/invoice.interface';
import {
  LucideMail,
  LucideSparkles,
  LucideSend,
  LucideX,
  LucidePaperclip,
  LucideCheckCircle2,
  LucideRefreshCw,
} from '@lucide/angular';

@Component({
  selector: 'app-send-invoice-dialog',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    LucideMail,
    LucideSparkles,
    LucideSend,
    LucideX,
    LucidePaperclip,
    LucideCheckCircle2,
    LucideRefreshCw,
  ],
  templateUrl: './send-invoice-dialog.component.html',
  styleUrls: ['./send-invoice-dialog.component.css'],
})
export class SendInvoiceDialogComponent implements OnInit, OnDestroy {
  @Input() isOpen = false;
  @Input() invoice!: Invoice;
  @Output() close = new EventEmitter<void>();

  public state = signal<AppState>(ngrxStore.getState());
  private unsubscribe?: () => void;

  public selectedTemplateId = 'tpl-1';
  public recipientEmail = '';
  public ccEmail = '';
  public subject = '';
  public body = '';
  public attachPdf = true;
  public isAiGenerating = false;
  public isSending = false;
  public sentSuccess = false;

  ngOnInit(): void {
    this.unsubscribe = ngrxStore.subscribe((newState) => {
      this.state.set(newState);
    });

    if (this.invoice) {
      this.recipientEmail = this.invoice.customerEmail || '';
      const currency = this.invoice.currency || 'USD';
      const amount = this.invoice.grandTotal || 0;
      this.subject = `Invoice #${this.invoice.invoiceNumber} from Apex Global Solutions`;
      this.body = `Dear ${this.invoice.customerName || 'Customer'},\n\nPlease review your invoice #${this.invoice.invoiceNumber} for ${currency} ${amount.toFixed(2)} due on ${this.invoice.dueDate}.\n\nThank you for your business!\n\nBest regards,\nApex Billing Team`;
    }
  }

  ngOnDestroy(): void {
    if (this.unsubscribe) {
      this.unsubscribe();
    }
  }

  public isLight(): boolean {
    return this.state().theme === 'light';
  }

  public emailTemplates(): any[] {
    return (
      this.state().emailSettings?.templates || [
        {
          id: 'tpl-1',
          name: 'Invoice Delivery',
          subject: 'Invoice #{{invoiceNumber}} from Apex Global Solutions',
          body: 'Dear {{customerName}},\n\nPlease review your invoice #{{invoiceNumber}} for {{currency}} {{grandTotal}} due on {{dueDate}}.\n\nThank you for your business!\n\nBest regards,\nApex Billing Team',
        },
      ]
    );
  }

  public onTemplateChange(templateId: string): void {
    const tpl = this.emailTemplates().find((t) => t.id === templateId);
    if (tpl && this.invoice) {
      const amount = this.invoice.grandTotal || 0;
      const parsedSubject = tpl.subject
        .replace('{{invoiceNumber}}', this.invoice.invoiceNumber)
        .replace('{{customerName}}', this.invoice.customerName || '');

      const parsedBody = tpl.body
        .replace('{{invoiceNumber}}', this.invoice.invoiceNumber)
        .replace('{{customerName}}', this.invoice.customerName || '')
        .replace('{{currency}}', this.invoice.currency || 'USD')
        .replace('{{grandTotal}}', amount.toFixed(2))
        .replace('{{balanceDue}}', (this.invoice.balanceDue || 0).toFixed(2))
        .replace('{{dueDate}}', this.invoice.dueDate);

      this.subject = parsedSubject;
      this.body = parsedBody;
    }
  }

  public async generateAiEmail(): Promise<void> {
    if (!this.invoice) return;
    this.isAiGenerating = true;

    try {
      // Simulate AI generation
      await new Promise((resolve) => setTimeout(resolve, 1500));

      const amount = this.invoice.grandTotal || 0;
      this.subject = `[Action Required] Invoice #${this.invoice.invoiceNumber} - ${this.invoice.customerName}`;
      this.body = `Dear ${this.invoice.customerName || 'Customer'},\n\nWe hope this email finds you well.\n\nPlease find attached invoice #${this.invoice.invoiceNumber} for ${this.invoice.currency || 'USD'} ${amount.toFixed(2)} due on ${this.invoice.dueDate}.\n\nIf you have any questions, please don't hesitate to reach out.\n\nBest regards,\nApex Billing Team`;
    } catch (error) {
      console.error('Error generating AI email:', error);
    } finally {
      this.isAiGenerating = false;
    }
  }

  public sendEmail(): void {
    if (!this.invoice) return;

    this.isSending = true;

    setTimeout(() => {
      // Update invoice status to 'sent' if it was draft
      const invStatus = this.invoice.status || '';
      if (invStatus.toLowerCase() === 'draft') {
        ngrxStore.dispatch({
          type: '[Invoice] Update Invoice',
          payload: {
            ...this.invoice,
            status: 'sent',
            updatedAt: new Date().toISOString(),
          },
        });
      }

      // Dispatch SignalR event
      ngrxStore.dispatch({
        type: '[SignalR] New Event Received',
        payload: {
          id: `sig-${Date.now()}`,
          timestamp: new Date().toLocaleTimeString(),
          title: 'Invoice Emailed to Client',
          message: `Dispatched invoice #${this.invoice.invoiceNumber} to ${this.recipientEmail}`,
          type: 'success',
        },
      });

      this.isSending = false;
      this.sentSuccess = true;

      setTimeout(() => {
        this.close.emit();
      }, 1200);
    }, 800);
  }
}
