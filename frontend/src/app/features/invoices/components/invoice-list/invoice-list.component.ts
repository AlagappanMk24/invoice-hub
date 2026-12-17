// components/invoice-list.component.ts
import { Component, OnInit, OnDestroy, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { AppState, ngrxStore } from '../../../../state/ngrx-store';
import { Invoice, InvoiceStatus } from '../../interfaces/invoice.interface';
import { SendInvoiceDialogComponent } from '../send-invoice-dialog/send-invoice-dialog.component';
import {
  LucideFileText,
  LucideSearch,
  LucideFilter,
  LucidePlusCircle,
  LucideDownload,
  LucideMail,
  LucideEye,
  LucideEdit,
  LucideTrash2,
  LucideChevronLeft,
  LucideChevronRight,
} from '@lucide/angular';
import { exportInvoicesToCsv } from '../../../../shared/services/csv-export.service';

@Component({
  selector: 'app-invoice-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    SendInvoiceDialogComponent,
    LucideFileText,
    LucideSearch,
    LucideFilter,
    LucidePlusCircle,
    LucideDownload,
    LucideMail,
    LucideEye,
    LucideEdit,
    LucideTrash2,
    LucideChevronLeft,
    LucideChevronRight,
  ],
  templateUrl: './invoice-list.component.html',
  styleUrls: ['./invoice-list.component.css'],
})
export class InvoiceListComponent implements OnInit, OnDestroy {
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  public pageTitle = signal<string>('Invoices Directory');
  public state = signal<AppState>(ngrxStore.getState());
  private unsubscribe?: () => void;

  public searchQuery = '';
  public statusFilter = 'all';
  public customerFilter = 'all';
  public currentPage = 1;
  public pageSize = 8;

  public selectedInvoiceIds = signal<string[]>([]);
  public selectedInvoiceForSend = signal<Invoice | null>(null);

  ngOnInit(): void {
    const routeTitle = this.route.snapshot.data?.['title'];
    if (routeTitle && routeTitle !== 'Invoices') {
      this.pageTitle.set(routeTitle);
    }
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

  public getIdAsString(id: string | number): string {
    return String(id);
  }

  public getDisplayStatus(status: string): string {
    if (!status) return '';
    return status.replace('_', ' ').replace('PartiallyPaid', 'Partially Paid');
  }

  public filteredInvoices(): Invoice[] {
    const invoices = this.state().invoices;
    const search = this.searchQuery.toLowerCase();

    return invoices.filter((inv) => {
      const matchesSearch =
        (inv.invoiceNumber || '').toLowerCase().includes(search) ||
        (inv.customerName || '').toLowerCase().includes(search) ||
        (inv.customerEmail || '').toLowerCase().includes(search);

      const invStatus = inv.status || inv.status || '';
      const matchesStatus =
        this.statusFilter === 'all' || invStatus === this.statusFilter;
      const matchesCustomer =
        this.customerFilter === 'all' ||
        String(inv.customerId) === this.customerFilter;

      return matchesSearch && matchesStatus && matchesCustomer;
    });
  }

  public paginatedInvoices(): Invoice[] {
    const filtered = this.filteredInvoices();
    const start = (this.currentPage - 1) * this.pageSize;
    const end = start + this.pageSize;
    return filtered.slice(start, end);
  }

  public totalPages(): number {
    return Math.ceil(this.filteredInvoices().length / this.pageSize) || 1;
  }

  public isAllSelected(): boolean {
    const filtered = this.filteredInvoices();
    return (
      filtered.length > 0 &&
      this.selectedInvoiceIds().length === filtered.length
    );
  }

  public isSelected(id: string): boolean {
    return this.selectedInvoiceIds().includes(id);
  }

  public toggleSelectAll(event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    if (checked) {
      this.selectedInvoiceIds.set(
        this.filteredInvoices().map((i) => this.getIdAsString(i.id)),
      );
    } else {
      this.selectedInvoiceIds.set([]);
    }
  }

  public toggleSelect(id: string): void {
    const current = this.selectedInvoiceIds();
    if (current.includes(id)) {
      this.selectedInvoiceIds.set(current.filter((i) => i !== id));
    } else {
      this.selectedInvoiceIds.set([...current, id]);
    }
  }

  public onSearchChange(): void {
    this.currentPage = 1;
  }

  public onFilterChange(): void {
    this.currentPage = 1;
  }

  public previousPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
    }
  }

  public nextPage(): void {
    if (this.currentPage < this.totalPages()) {
      this.currentPage++;
    }
  }

  public exportSelected(): void {
    const selected = this.state().invoices.filter((i) =>
      this.selectedInvoiceIds().includes(this.getIdAsString(i.id)),
    );
    if (selected.length > 0) {
      exportInvoicesToCsv(selected);
    }
  }

  public createInvoice(): void {
    this.router.navigate(['/invoices/create']);
  }

  public viewInvoice(id: string): void {
    this.router.navigate(['/invoices/view', id]);
  }

  public editInvoice(id: string): void {
    this.router.navigate(['/invoices/edit', id]);
  }

  public deleteInvoice(id: string, invoiceNumber: string): void {
    if (confirm(`Are you sure you want to delete invoice ${invoiceNumber}?`)) {
      ngrxStore.dispatch({ type: '[Invoice] Delete Invoice', payload: id });
    }
  }

  public openSendDialog(invoice: Invoice): void {
    this.selectedInvoiceForSend.set(invoice);
  }

  public closeSendDialog(): void {
    this.selectedInvoiceForSend.set(null);
  }

  public getStatusBadgeClass(status: string): string {
    const statusLower = (status || '').toLowerCase();
    const base =
      'px-2.5 py-1 rounded-full text-[10px] font-bold uppercase tracking-wider border ';

    switch (statusLower) {
      case 'paid':
        return (
          base +
          (this.isLight()
            ? 'bg-emerald-100 text-emerald-800 border-emerald-300'
            : 'bg-emerald-500/20 text-emerald-300 border-emerald-500/30')
        );
      case 'overdue':
        return (
          base +
          (this.isLight()
            ? 'bg-rose-100 text-rose-800 border-rose-300'
            : 'bg-rose-500/20 text-rose-300 border-rose-500/30')
        );
      case 'partially_paid':
      case 'partiallypaid':
        return (
          base +
          (this.isLight()
            ? 'bg-amber-100 text-amber-800 border-amber-300'
            : 'bg-amber-500/20 text-amber-300 border-amber-500/30')
        );
      case 'sent':
        return (
          base +
          (this.isLight()
            ? 'bg-blue-100 text-blue-800 border-blue-300'
            : 'bg-blue-500/20 text-blue-300 border-blue-500/30')
        );
      case 'viewed':
        return (
          base +
          (this.isLight()
            ? 'bg-indigo-100 text-indigo-800 border-indigo-300'
            : 'bg-indigo-500/20 text-indigo-300 border-indigo-500/30')
        );
      default:
        return (
          base +
          (this.isLight()
            ? 'bg-slate-100 text-slate-700 border-slate-300'
            : 'bg-slate-700 text-slate-300 border-slate-600')
        );
    }
  }
}
