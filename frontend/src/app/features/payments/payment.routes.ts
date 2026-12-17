import { Routes } from '@angular/router';
import { PaymentManagerComponent } from './components/payment-manager/payment-manager.component';

export const PAYMENT_ROUTES: Routes = [
  { path: '', component: PaymentManagerComponent, data: { title: 'Payments', breadcrumb: 'Payments' } },
];
