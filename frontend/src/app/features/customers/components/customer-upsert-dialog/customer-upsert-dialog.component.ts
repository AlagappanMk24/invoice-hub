// customer-upsert-dialog.component.ts
import {
  Component,
  Input,
  Output,
  EventEmitter,
  OnInit,
  OnChanges,
  SimpleChanges,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import {
  LucideX,
  LucideUserPlus,
  LucideEdit,
  LucideBuilding2,
  LucideMail,
  LucidePhone,
  LucideMapPin,
} from '@lucide/angular';
import { ngrxStore } from '../../../../state/ngrx-store';
import { Customer } from '../../../../types/customer';

@Component({
  selector: 'app-customer-upsert-dialog',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    LucideX,
    LucideUserPlus,
    LucideEdit,
    LucideBuilding2,
    LucideMail,
    LucidePhone,
    LucideMapPin,
  ],
  templateUrl: './customer-upsert-dialog.component.html',
  styleUrls: ['./customer-upsert-dialog.component.css'],
})
export class CustomerUpsertDialogComponent implements OnInit, OnChanges {
  @Input() isOpen = false;
  @Input() customer: Customer | null = null;
  @Input() isLight = true;
  @Output() close = new EventEmitter<void>();
  @Output() saveSuccess = new EventEmitter<Customer>();

  public companyName = '';
  public contactName = '';
  public email = '';
  public phone = '';
  public taxId = '';
  public street = '';
  public city = '';
  public stateName = '';
  public postalCode = '';
  public paymentTermsDays = 30;
  public currencyPreference = 'USD';
  public errorMessage = '';

  ngOnInit(): void {
    this.loadCustomerData();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['customer'] || changes['isOpen']) {
      this.loadCustomerData();
    }
  }

  private loadCustomerData(): void {
    if (this.customer) {
      this.companyName = this.customer.companyName || this.customer.name || '';
      this.contactName = this.customer.contactName || '';
      this.email = this.customer.email || '';
      this.phone = this.customer.phone || '';
      this.taxId = this.customer.taxId || '';
      this.street = this.customer.billingAddress?.street || '';
      this.city = this.customer.billingAddress?.city || '';
      this.stateName = this.customer.billingAddress?.state || '';
      this.postalCode = this.customer.billingAddress?.postalCode || '';
      this.paymentTermsDays = this.customer.paymentTermsDays || 30;
      this.currencyPreference = this.customer.currencyPreference || 'USD';
    } else {
      this.resetForm();
    }
    this.errorMessage = '';
  }

  private resetForm(): void {
    this.companyName = '';
    this.contactName = '';
    this.email = '';
    this.phone = '';
    this.taxId = '';
    this.street = '';
    this.city = '';
    this.stateName = '';
    this.postalCode = '';
    this.paymentTermsDays = 30;
    this.currencyPreference = 'USD';
  }

  public handleSave(): void {
    if (!this.companyName.trim()) {
      this.errorMessage = 'Company Name is required.';
      return;
    }
    if (!this.email.trim()) {
      this.errorMessage = 'Email Address is required.';
      return;
    }

    const payload: Customer = {
      id: this.customer?.id || `cust-${Date.now()}`,
      companyName: this.companyName.trim(),
      name: this.companyName.trim(),
      customerName: this.companyName.trim(),
      contactName: this.contactName.trim() || this.companyName.trim(),
      email: this.email.trim(),
      phone: this.phone.trim(),
      taxId: this.taxId.trim(),
      billingAddress: {
        street: this.street.trim(),
        city: this.city.trim(),
        state: this.stateName.trim(),
        postalCode: this.postalCode.trim(),
        country: 'United States',
      },
      paymentTermsDays: this.paymentTermsDays,
      currencyPreference: this.currencyPreference,
      status: this.customer?.status || 'active',
      totalInvoiced: this.customer?.totalInvoiced || 0,
      totalPaid: this.customer?.totalPaid || 0,
      balanceOutstanding: this.customer?.balanceOutstanding || 0,
      createdAt:
        this.customer?.createdAt || new Date().toISOString().slice(0, 10),
    };

    if (this.customer) {
      ngrxStore.dispatch({ type: '[Customer] Update Customer', payload });
    } else {
      ngrxStore.dispatch({ type: '[Customer] Add Customer', payload });
    }

    this.saveSuccess.emit(payload);
    this.close.emit();
  }
}
