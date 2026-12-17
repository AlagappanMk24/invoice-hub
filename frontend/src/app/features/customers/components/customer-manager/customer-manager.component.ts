import { Component, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { exportCustomersToCsv } from '../../../../shared/services/csv-export.service';
import { AppState, ngrxStore } from '../../../../state/ngrx-store';
import { Customer } from '../../../../types/customer';
import { CustomerUpsertDialogComponent } from '../customer-upsert-dialog/customer-upsert-dialog.component';
import {
  LucideUsers,
  LucideDownload,
  LucideCirclePlus,
  LucideSearch,
  LucideBuilding2,
  LucidePencil,
  LucideMail,
  LucidePhone,
} from '@lucide/angular';

@Component({
  selector: 'app-customer-manager',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    CustomerUpsertDialogComponent,
    LucideUsers,
    LucideDownload,
    LucideCirclePlus,
    LucideSearch,
    LucideBuilding2,
    LucidePencil,
    LucideMail,
    LucidePhone,
  ],
  templateUrl: './customer-manager.component.html',
  styleUrls: ['./customer-manager.component.css'],
})
export class CustomerManagerComponent implements OnInit, OnDestroy {
  public state = signal<AppState>(ngrxStore.getState());
  public searchQuery = '';
  public showModal = false;
  public editingCustomer: Customer | null = null;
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

  public filteredCustomers(): Customer[] {
    const q = this.searchQuery.toLowerCase();
    return this.state().customers.filter((c) => {
      const nameMatch = (c.companyName || '').toLowerCase().includes(q);
      const contactMatch = (c.contactName || '').toLowerCase().includes(q);
      const emailMatch = (c.email || '').toLowerCase().includes(q);
      return nameMatch || contactMatch || emailMatch;
    });
  }

  public handleOpenAdd(): void {
    this.editingCustomer = null;
    this.showModal = true;
  }

  public handleOpenEdit(customer: Customer): void {
    this.editingCustomer = customer;
    this.showModal = true;
  }

  public exportCsv(): void {
    exportCustomersToCsv(this.state().customers);
  }
}
