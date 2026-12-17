import { Routes } from '@angular/router';
import { TaxDiscountSettingsComponent } from './components/tax-discount-settings/tax-discount-settings.component';

export const TAX_DISCOUNT_ROUTES: Routes = [
  { path: '', component: TaxDiscountSettingsComponent, data: { title: 'Tax Settings', breadcrumb: 'Tax Settings' } },
];
