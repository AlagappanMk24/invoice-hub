import { Routes } from '@angular/router';
import { InvoiceSettingsComponent } from './components/invoice-settings/invoice-settings.component';

export const INVOICE_SETTINGS_ROUTES: Routes = [
  { path: '', component: InvoiceSettingsComponent, data: { title: 'Invoice Settings', breadcrumb: 'Invoice Settings' } },
];
