import { Component, OnInit, OnDestroy, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AppState, ngrxStore } from '@app/state/ngrx-store';
import { TaxRate, DiscountRule, TaxDiscountSettings } from '@app/types/tax';
import { LucideTag, LucidePercent, LucidePlus } from '@lucide/angular';

@Component({
  selector: 'app-tax-discount-settings',
  standalone: true,
  imports: [CommonModule, FormsModule, LucideTag, LucidePercent, LucidePlus],
  templateUrl: './tax-discount-settings.component.html',
  styleUrls: ['./tax-discount-settings.component.css'],
})
export class TaxDiscountSettingsComponent implements OnInit, OnDestroy {
  private router = inject(Router);
  public state = signal<AppState>(ngrxStore.getState());
  public showTaxModal = false;
  public taxName = '';
  public taxRate = 10;
  public taxCode = '';

  public showDiscountModal = false;
  public discountName = '';
  public discountType: 'percentage' | 'fixed' = 'percentage';
  public discountValue = 5;
  public discountDescription = '';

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

  public activeModeCount(): number {
    const s = this.state().taxDiscountSettings;
    return [
      s.enableLineItemTax,
      s.enableLineItemDiscount,
      s.enableOverallTax,
      s.enableOverallDiscount,
    ].filter(Boolean).length;
  }

  public toggleSetting(key: keyof TaxDiscountSettings): void {
    const current = this.state().taxDiscountSettings;
    ngrxStore.dispatch({
      type: '[Tax] Update Tax Discount Settings',
      payload: { [key]: !current[key] },
    });
  }

  public toggleTaxRateActive(id: string): void {
    ngrxStore.dispatch({ type: '[Tax] Toggle Tax Rate Active', payload: id });
  }

  public toggleDiscountRuleActive(id: string): void {
    ngrxStore.dispatch({
      type: '[Tax] Toggle Discount Rule Active',
      payload: id,
    });
  }

  public goToCreateInvoice(): void {
    this.router.navigate(['/invoices/create']);
  }

  public openAddTaxModal(): void {
    this.taxName = '';
    this.taxCode = '';
    this.taxRate = 10;
    this.showTaxModal = true;
  }

  public handleAddTax(): void {
    if (!this.taxName || !this.taxCode) return;
    const newTax: TaxRate = {
      id: `tax-${Date.now()}`,
      name: this.taxName,
      rate: Math.max(0, Number(this.taxRate) || 0),
      code: this.taxCode.toUpperCase(),
      isCompound: false,
      isDefault: false,
      isActive: true,
    };
    ngrxStore.dispatch({ type: '[Tax] Add Tax Rate', payload: newTax });
    this.showTaxModal = false;
  }

  public openAddDiscountModal(): void {
    this.discountName = '';
    this.discountType = 'percentage';
    this.discountValue = 5;
    this.discountDescription = '';
    this.showDiscountModal = true;
  }

  public handleAddDiscount(): void {
    if (!this.discountName) return;
    const newRule: DiscountRule = {
      id: `disc-${Date.now()}`,
      name: this.discountName,
      type: this.discountType,
      value: Math.max(0, Number(this.discountValue) || 0),
      description: this.discountDescription || 'Custom discount rule',
      isActive: true,
    };
    ngrxStore.dispatch({ type: '[Tax] Add Discount Rule', payload: newRule });
    this.showDiscountModal = false;
  }
}
