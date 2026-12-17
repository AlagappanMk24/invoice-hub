// // core/services/navigation.service.ts
// import { Injectable, inject } from '@angular/core';
// import { Router, NavigationEnd, Event } from '@angular/router';
// import { filter } from 'rxjs/operators';
// import { ngrxStore, AppState } from '../../state/ngrx-store';

// @Injectable({
//   providedIn: 'root'
// })
// export class NavigationService {
//   private router = inject(Router);
//   private currentRoute: string = '';

//   constructor() {
//     this.router.events.pipe(
//       filter((event: Event): event is NavigationEnd => event instanceof NavigationEnd)
//     ).subscribe((event: NavigationEnd) => {
//       this.currentRoute = event.urlAfterRedirects;
//       // Update store with current route
//       const view = this.getViewFromRoute(event.urlAfterRedirects);
//       if (view) {
//         ngrxStore.setActiveView(view as AppState['activeView']);
//       }
//     });
//   }

//   private getViewFromRoute(url: string): string | null {
//     if (url.includes('/dashboard')) return 'dashboard';
//     if (url.includes('/invoices/list')) return 'invoice-list';
//     if (url.includes('/invoices/create')) return 'invoice-upsert';
//     if (url.includes('/invoices/edit')) return 'invoice-upsert';
//     if (url.includes('/invoices/view')) return 'invoice-display';
//     if (url.includes('/customers')) return 'customers';
//     if (url.includes('/payments')) return 'payments';
//     if (url.includes('/company')) return 'company';
//     if (url.includes('/recurring')) return 'recurring';
//     if (url.includes('/settings/invoice')) return 'invoice-settings';
//     if (url.includes('/settings/tax')) return 'tax-settings';
//     if (url.includes('/settings/email')) return 'email-settings';
//     if (url.includes('/audit')) return 'audit-logs';
//     if (url.includes('/quotes')) return 'quotes';
//     if (url.includes('/credit-notes')) return 'credit-notes';
//     if (url.includes('/api-docs')) return 'api-docs';
//     if (url.includes('/angular-code')) return 'angular-code';
//     return null;
//   }

//   navigateTo(commands: any[], extras?: any): Promise<boolean> {
//     return this.router.navigate(commands, extras);
//   }

//   getCurrentRoute(): string {
//     return this.currentRoute;
//   }
// }