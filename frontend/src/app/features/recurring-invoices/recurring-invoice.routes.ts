import { Routes } from '@angular/router';
import { RecurringInvoicesComponent } from './components/recurring-invoices/recurring-invoices.component';

export const RECURRING_INVOICE_ROUTES: Routes = [
  { path: '', component: RecurringInvoicesComponent, data: { title: 'Recurring Invoices', breadcrumb: 'Recurring Invoices' } },
];
