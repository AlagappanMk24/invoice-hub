import { Component, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { exportPaymentsToCsv } from '@app/shared/services/csv-export.service';
import { AppState, ngrxStore } from '@app/state/ngrx-store';
import {
  LucideCreditCard,
  LucideDownload,
  LucideSearch,
} from '@lucide/angular';

@Component({
  selector: 'app-payment-manager',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    LucideCreditCard,
    LucideDownload,
    LucideSearch,
  ],
  templateUrl: './payment-manager.component.html',
  styleUrls: ['./payment-manager.component.css'],
})
export class PaymentManagerComponent implements OnInit, OnDestroy {
  public state = signal<AppState>(ngrxStore.getState());
  public searchQuery = '';
  private unsubscribe?: () => void;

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

  public filteredPayments() {
    const q = this.searchQuery.toLowerCase();
    return this.state().payments.filter(
      (p) =>
        p.paymentNumber.toLowerCase().includes(q) ||
        p.invoiceNumber.toLowerCase().includes(q) ||
        p.customerName.toLowerCase().includes(q) ||
        p.paymentMethod.toLowerCase().includes(q),
    );
  }

  public exportCsv(): void {
    exportPaymentsToCsv(this.state().payments);
  }
}
