import { Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { toSignal } from '@angular/core/rxjs-interop';
import { LucideEye, LucideReceiptText } from '@lucide/angular';
import { DataGridShellComponent } from '../../../../shared/components/data-grid-shell/data-grid-shell.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { DataGridFilterOption } from '../../../../shared/models/data-grid.model';
import { exportToCsv } from '../../../../shared/services/csv-export.service';
import { CreditNote } from '../../models/credit-note.model';
import { CreditNoteService } from '../../services/credit-note.service';

const PAGE_SIZE = 10;

@Component({
  selector: 'app-credit-note-list',
  standalone: true,
  imports: [
    CommonModule,
    DataGridShellComponent,
    StatusBadgeComponent,
    LucideEye,
    LucideReceiptText,
  ],
  templateUrl: './credit-note-list.component.html',
  styleUrls: ['./credit-note-list.component.css'],
})
export class CreditNoteListComponent {
  private readonly creditNoteService = inject(CreditNoteService);
  readonly search = signal('');
  readonly statusFilter = signal('all');
  readonly page = signal(1);
  readonly expandedCreditNoteId = signal<string | null>(null);
  readonly statusOptions: readonly DataGridFilterOption[] = [
    { value: 'all', label: 'All Credit Note Statuses' },
    { value: 'draft', label: 'Draft' },
    { value: 'issued', label: 'Issued' },
    { value: 'partially_applied', label: 'Partially Applied' },
    { value: 'applied', label: 'Applied' },
    { value: 'refunded', label: 'Refunded' },
    { value: 'void', label: 'Void' },
  ];
  readonly creditNotes = toSignal(this.creditNoteService.getCreditNotes(), {
    initialValue: [],
  });
  readonly filteredCreditNotes = computed(() => {
    const query = this.search().trim().toLowerCase();
    return this.creditNotes().filter(
      (note) =>
        (this.statusFilter() === 'all' ||
          note.status === this.statusFilter()) &&
        [
          note.creditNoteNumber,
          note.invoiceNumber ?? '',
          note.customerName,
          note.reason,
          note.status,
        ].some((value) => value.toLowerCase().includes(query)),
    );
  });
  readonly totalPages = computed(() =>
    Math.max(1, Math.ceil(this.filteredCreditNotes().length / PAGE_SIZE)),
  );
  readonly paginatedCreditNotes = computed(() => {
    const start = (this.page() - 1) * PAGE_SIZE;
    return this.filteredCreditNotes().slice(start, start + PAGE_SIZE);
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
    this.expandedCreditNoteId.set(
      this.expandedCreditNoteId() === id ? null : id,
    );
  }

  exportCsv(): void {
    const rows = this.filteredCreditNotes().map((note: CreditNote) => ({
      CreditNoteNumber: note.creditNoteNumber,
      InvoiceNumber: note.invoiceNumber ?? '',
      CustomerName: note.customerName,
      IssueDate: note.issueDate,
      Status: note.status,
      Reason: note.reason,
      Currency: note.currency,
      TotalCredit: note.totalCredit,
      AmountApplied: note.amountApplied,
      RemainingCredit: note.remainingCredit,
    }));
    exportToCsv(
      `Credit_Notes_Report_${new Date().toISOString().slice(0, 10)}`,
      rows,
    );
  }
}
