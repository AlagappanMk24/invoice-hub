// app/app.routes.ts
import { Routes } from '@angular/router';
import { FinancialDashboardComponent } from './features/dashboard/components/financial-dashboard/financial-dashboard.component';
import { InvoiceListComponent } from './features/invoices/components/invoice-list/invoice-list.component';
import { InvoiceUpsertComponent } from './features/invoices/components/invoice-upsert/invoice-upsert.component';
import { CustomerManagerComponent } from './features/customers/components/customer-manager/customer-manager.component';
import { LoginComponent } from './features/auth/components/sign-in/login.component';
import { guestGuard } from './core/guards/guest.guard';
import { RegisterComponent } from './features/auth/components/sign-up/register.component';
import { InvoiceDisplayComponent } from './features/invoices/components/invoice-display/invoice-display.component';
import { QuoteListComponent } from './features/quotes-proforma/components/quote-list/quote-list.component';
import { CreditNoteListComponent } from './features/credit-notes/components/credit-note-list/credit-note-list.component';
import { AuthGuard } from './core/guards/auth.guard';
import { OtpVerificationComponent } from './features/auth/components/otp-verification/otp-verification.component';
import { ForgotPasswordComponent } from './features/auth/components/forgot-password/forgot-password.component';
import { ResetPasswordComponent } from './features/auth/components/reset-password/reset-password.component';
import { OAuthCallbackComponent } from './features/auth/components/oauth-callback/oauth-callback.component';
import { LandingPageComponent } from './features/landing/components/landing-page/landing-page.component';
import { WorkspaceLayoutComponent } from './core/layout/workspace-layout/workspace-layout.component';

export const routes: Routes = [
  // Public Landing Page (no header / no sidebar)
  {
    path: '',
    component: LandingPageComponent,
    canActivate: [guestGuard],
    pathMatch: 'full',
    data: { title: 'InvoiceHub — B2B Invoicing & Payment Platform' },
  },
  {
    path: 'landing',
    redirectTo: '',
    pathMatch: 'full',
  },

  // Public Auth Routes (no header / no sidebar)
  {
    path: 'register',
    component: RegisterComponent,
    canActivate: [guestGuard],
    data: { title: 'Create Account — InvoiceHub' },
  },
  {
    path: 'login',
    component: LoginComponent,
    canActivate: [guestGuard],
    data: { title: 'Sign In — InvoiceHub' },
  },
  {
    path: 'verify-otp',
    component: OtpVerificationComponent,
    canActivate: [guestGuard], // for testing UI
    data: { title: 'Verify OTP — InvoiceHub' },
  },
  {
    path: '2fa',
    redirectTo: 'verify-otp',
    pathMatch: 'full',
  },
  {
    path: 'forgot-password',
    component: ForgotPasswordComponent,
    data: { title: 'Forgot Password — InvoiceHub' },
  },
  {
    path: 'reset-password',
    component: ResetPasswordComponent,
    data: { title: 'Reset Password — InvoiceHub' },
  },
  {
    path: 'auth/callback',
    component: OAuthCallbackComponent,
    data: { title: 'Authentication Callback — InvoiceHub' },
  },

  // Protected Workspace Shell Layout (renders <app-sidebar> + <app-header>)
  {
    path: '',
    component: WorkspaceLayoutComponent,
    canActivate: [AuthGuard],
    canActivateChild: [AuthGuard],
    children: [
      {
        path: 'dashboard',
        component: FinancialDashboardComponent,
        data: { title: 'Dashboard', breadcrumb: 'Dashboard' },
      },
      {
        path: 'invoices',
        children: [
          { path: '', redirectTo: 'list', pathMatch: 'full' },
          {
            path: 'list',
            component: InvoiceListComponent,
            data: { title: 'Invoices', breadcrumb: 'Invoice List' },
          },
          {
            path: 'create',
            component: InvoiceUpsertComponent,
            data: { title: 'Create Invoice', breadcrumb: 'Create Invoice' },
          },
          {
            path: 'edit/:id',
            component: InvoiceUpsertComponent,
            data: { title: 'Edit Invoice', breadcrumb: 'Edit Invoice' },
          },
          {
            path: 'view/:id',
            component: InvoiceDisplayComponent,
            data: { title: 'View Invoice', breadcrumb: 'View Invoice' },
          },
        ],
      },
      {
        path: 'customers',
        children: [
          {
            path: '',
            component: CustomerManagerComponent,
            data: { title: 'Customers', breadcrumb: 'Customers' },
          },
        ],
      },
      {
        path: 'payments',
        loadChildren: () =>
          import('./features/payments/payment.routes').then(
            (m) => m.PAYMENT_ROUTES,
          ),
      },
      {
        path: 'company',
        loadChildren: () =>
          import('./features/settings/company-profile/company-profile.routes').then(
            (m) => m.COMPANY_PROFILE_ROUTES,
          ),
      },
      {
        path: 'recurring',
        loadChildren: () =>
          import('./features/recurring-invoices/recurring-invoice.routes').then(
            (m) => m.RECURRING_INVOICE_ROUTES,
          ),
      },
      {
        path: 'quotes',
        component: QuoteListComponent,
        data: { title: 'Quotes & Proforma', breadcrumb: 'Quotes & Proforma' },
      },
      {
        path: 'credit-notes',
        component: CreditNoteListComponent,
        data: { title: 'Credit Notes', breadcrumb: 'Credit Notes' },
      },
      {
        path: 'settings',
        children: [
          { path: '', redirectTo: 'invoice', pathMatch: 'full' },
          {
            path: 'invoice',
            loadChildren: () =>
              import('./features/settings/invoice-settings/invoice-settings.routes').then(
                (m) => m.INVOICE_SETTINGS_ROUTES,
              ),
          },
          {
            path: 'tax',
            loadChildren: () =>
              import('./features/settings/tax-discount/tax-discount.routes').then(
                (m) => m.TAX_DISCOUNT_ROUTES,
              ),
          },
          {
            path: 'email',
            loadChildren: () =>
              import('./features/settings/email-settings/email-settings.routes').then(
                (m) => m.EMAIL_SETTINGS_ROUTES,
              ),
          },
        ],
      },
      {
        path: 'audit',
        loadChildren: () =>
          import('./features/audit-log/audit-log.routes').then(
            (m) => m.AUDIT_LOG_ROUTES,
          ),
      },
    ],
  },

  // Fallback
  {
    path: '**',
    redirectTo: '',
  },
];
