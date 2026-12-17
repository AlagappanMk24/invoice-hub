import { Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { toSignal } from '@angular/core/rxjs-interop';
import { LucideEye, LucideFileStack } from '@lucide/angular';
import { DataGridShellComponent } from '../../../../shared/components/data-grid-shell/data-grid-shell.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { DataGridFilterOption } from '../../../../shared/models/data-grid.model';
import { exportToCsv } from '../../../../shared/services/csv-export.service';
import { Quote } from '../../models/quote.model';
import { QuoteService } from '../../services/quote.service';

const PAGE_SIZE = 10;

@Component({
  selector: 'app-quote-list',
  standalone: true,
  imports: [CommonModule, DataGridShellComponent, StatusBadgeComponent, LucideEye, LucideFileStack],
  templateUrl: './quote-list.component.html',
  styleUrls: ['./quote-list.component.css'],
})
export class QuoteListComponent {
  private readonly quoteService = inject(QuoteService);
  readonly search = signal('');
  readonly statusFilter = signal('all');
  readonly page = signal(1);
  readonly expandedQuoteId = signal<string | null>(null);
  readonly statusOptions: readonly DataGridFilterOption[] = [
    { value: 'all', label: 'All Quote Statuses' },
    { value: 'draft', label: 'Draft' },
    { value: 'sent', label: 'Sent' },
    { value: 'accepted', label: 'Accepted' },
    { value: 'declined', label: 'Declined' },
    { value: 'expired', label: 'Expired' },
    { value: 'converted', label: 'Converted' },
  ];
  readonly quotes = toSignal(this.quoteService.getQuotes(), { initialValue: [] });
  readonly filteredQuotes = computed(() => {
    const query = this.search().trim().toLowerCase();
    return this.quotes().filter((quote) =>
      (this.statusFilter() === 'all' || quote.status === this.statusFilter()) &&
      [quote.quoteNumber, quote.customerName, quote.customerEmail, quote.status]
        .some((value) => value.toLowerCase().includes(query)),
    );
  });
  readonly totalPages = computed(() => Math.max(1, Math.ceil(this.filteredQuotes().length / PAGE_SIZE)));
  readonly paginatedQuotes = computed(() => {
    const start = (this.page() - 1) * PAGE_SIZE;
    return this.filteredQuotes().slice(start, start + PAGE_SIZE);
  });

  setSearch(value: string): void {
    this.search.set(value);
    this.page.set(1);
  }

  setStatusFilter(value: string): void {
    this.statusFilter.set(value);
    this.page.set(1);
  }

  toggleDetails(id: string): void {
    this.expandedQuoteId.set(this.expandedQuoteId() === id ? null : id);
  }

  exportCsv(): void {
    const rows = this.filteredQuotes().map((quote: Quote) => ({
      QuoteNumber: quote.quoteNumber,
      CustomerName: quote.customerName,
      CustomerEmail: quote.customerEmail,
      IssueDate: quote.issueDate,
      ExpirationDate: quote.expirationDate,
      Status: quote.status,
      Currency: quote.currency,
      Subtotal: quote.subtotal,
      TaxTotal: quote.taxTotal,
      DiscountTotal: quote.discountTotal,
      GrandTotal: quote.grandTotal,
    }));
    exportToCsv(`Quotes_Report_${new Date().toISOString().slice(0, 10)}`, rows);
  }
}
