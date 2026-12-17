// components/sidebar.component.ts
import { Component, OnInit, OnDestroy, signal, inject, HostListener } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule, NavigationEnd } from '@angular/router';
import { filter, distinctUntilChanged } from 'rxjs/operators';
import {
  LucideBuilding2,
  LucideChevronDown,
  LucideChevronRight,
  LucideCode2,
  LucideCreditCard,
  LucideFileStack,
  LucideFileText,
  LucideFolderKanban,
  LucideLayoutDashboard,
  LucideLock,
  LucideMail,
  LucidePlusCircle,
  LucideRepeat,
  LucideSettings,
  LucideShieldCheck,
  LucideTags,
  LucideUndo2,
  LucideUsers,
  LucideZap,
  LucideX,
} from '@lucide/angular';
import { AppState, ngrxStore } from '../../../state/ngrx-store';
import { AuthService } from '../../../features/auth/services/auth.service';
import { toSignal } from '@angular/core/rxjs-interop';

interface NavItem {
  id: string;
  label: string;
  icon: string;
  route: string;
  roles: string[];
  matchPrefixes?: string[];
  staticBadge?: string;
  dynamicBadge?: string;
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    LucideLayoutDashboard,
    LucideFolderKanban,
    LucideChevronDown,
    LucideChevronRight,
    LucideLock,
    LucideFileText,
    LucidePlusCircle,
    LucideRepeat,
    LucideFileStack,
    LucideUndo2,
    LucideCreditCard,
    LucideSettings,
    LucideUsers,
    LucideBuilding2,
    LucideTags,
    LucideMail,
    LucideZap,
    LucideCode2,
    LucideShieldCheck,
    LucideX,
  ],
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.css'],
})
export class SidebarComponent implements OnInit, OnDestroy {
  private readonly auth = inject(AuthService);
  private readonly currentUser = toSignal(this.auth.currentUser$, { initialValue: null });
  private router = inject(Router);
  public state = signal<AppState>(ngrxStore.getState());
  public invoicesOpen = true;
  public isMobileView = signal<boolean>(
    typeof window !== 'undefined' ? window.innerWidth < 768 : false,
  );
  public activeRoute = signal<string>('');
  public hoveredItem = signal<string | null>(null);
  public isHovering = signal<boolean>(false);
  
  private unsubscribe?: () => void;
  private routerSubscription?: any;
  private hoverTimeout?: any;

  public dashboardItem: NavItem = {
    id: 'dashboard',
    label: 'Executive Dashboard',
    icon: 'layout-dashboard',
    route: '/dashboard',
    roles: ['SuperAdmin', 'Admin', 'User', 'Customer'],
  };

  public invoiceSubmenu: NavItem[] = [
    {
      id: 'invoice-list',
      label: 'All Invoices',
      icon: 'file-text',
      route: '/invoices/list',
      matchPrefixes: ['/invoices/list', '/invoices/edit', '/invoices/view'],
      roles: ['SuperAdmin', 'Admin', 'User', 'Customer'],
      dynamicBadge: 'invoicesCount',
    },
    {
      id: 'invoice-create',
      label: 'Create New Invoice',
      icon: 'plus-circle',
      route: '/invoices/create',
      roles: ['SuperAdmin', 'Admin', 'User'],
      staticBadge: 'New',
    },
    {
      id: 'recurring',
      label: 'Recurring Invoices',
      icon: 'repeat',
      route: '/recurring',
      roles: ['SuperAdmin', 'Admin', 'User'],
      dynamicBadge: 'recurringCount',
    },
    {
      id: 'quotes',
      label: 'Quotes & Proforma',
      icon: 'file-stack',
      route: '/quotes',
      roles: ['SuperAdmin', 'Admin', 'User'],
      staticBadge: 'Proforma',
    },
    {
      id: 'credit-notes',
      label: 'Credit Notes',
      icon: 'undo-2',
      route: '/credit-notes',
      roles: ['SuperAdmin', 'Admin', 'User'],
      staticBadge: 'Adjust',
    },
    {
      id: 'payments',
      label: 'Payments Received',
      icon: 'credit-card',
      route: '/payments',
      roles: ['SuperAdmin', 'Admin', 'User', 'Customer'],
      dynamicBadge: 'paymentsCount',
    },
    {
      id: 'invoice-settings',
      label: 'Invoice Settings',
      icon: 'settings',
      route: '/settings/invoice',
      roles: ['SuperAdmin', 'Admin'],
    },
  ];

  public secondaryNavItems: NavItem[] = [
    {
      id: 'customers',
      label: 'Customers & CRM',
      icon: 'users',
      route: '/customers',
      roles: ['SuperAdmin', 'Admin', 'User'],
      dynamicBadge: 'customersCount',
    },
    {
      id: 'company',
      label: 'Company Profiles',
      icon: 'building',
      route: '/company',
      roles: ['SuperAdmin', 'Admin'],
    },
    {
      id: 'tax-settings',
      label: 'Tax & Discounts',
      icon: 'tags',
      route: '/settings/tax',
      roles: ['SuperAdmin', 'Admin'],
    },
    {
      id: 'email-settings',
      label: 'Email Templates',
      icon: 'mail',
      route: '/settings/email',
      roles: ['SuperAdmin', 'Admin'],
    },
    {
      id: 'audit-logs',
      label: 'Audit & Compliance',
      icon: 'shield',
      route: '/audit',
      roles: ['SuperAdmin'],
    },
  ];

  ngOnInit(): void {
    this.unsubscribe = ngrxStore.subscribe((newState) => {
      this.state.set(newState);
      if (newState.sidebarCollapsed) {
        this.isHovering.set(false);
        this.hoveredItem.set(null);
      }
    });

    this.checkMobileView();

    // Set initial active route
    this.activeRoute.set(this.normalizeUrl(this.router.url));
    if (this.isInvoicesSectionActive()) {
      this.invoicesOpen = true;
    }

    this.routerSubscription = this.router.events
      .pipe(
        filter((event): event is NavigationEnd => event instanceof NavigationEnd),
        distinctUntilChanged(),
      )
      .subscribe((event) => {
        this.activeRoute.set(this.normalizeUrl(event.urlAfterRedirects || event.url));
        if (this.isInvoicesSectionActive()) {
          this.invoicesOpen = true;
        }
        if (this.isMobileView()) {
          this.closeMobile();
        }
      });
  }

  ngOnDestroy(): void {
    if (this.unsubscribe) {
      this.unsubscribe();
    }
    if (this.routerSubscription) {
      this.routerSubscription.unsubscribe();
    }
    if (this.hoverTimeout) {
      clearTimeout(this.hoverTimeout);
    }
  }

  @HostListener('window:resize')
  public checkMobileView(): void {
    if (typeof window === 'undefined') return;
    const isMobile = window.innerWidth < 768;
    this.isMobileView.set(isMobile);
    if (!isMobile && this.state().mobileSidebarOpen) {
      ngrxStore.dispatch({ type: '[UI] Set Mobile Sidebar', payload: false });
    }
  }

  @HostListener('document:keydown.escape')
  public onEscapeKey(): void {
    if (this.isMobileOpen()) {
      this.closeMobile();
    }
  }

  public isLight(): boolean {
    return this.state().theme === 'light';
  }

  public isCollapsed(): boolean {
    return !this.isMobileView() && this.state().sidebarCollapsed;
  }

  public isMobileOpen(): boolean {
    return this.isMobileView() && this.state().mobileSidebarOpen;
  }

  private normalizeUrl(url: string): string {
    const clean = (url || '').split('?')[0].split('#')[0];
    return clean === '/' || clean === '' ? '/dashboard' : clean;
  }

  public isActive(route: string): boolean {
    if (!route) return false;
    const currentRoute = this.activeRoute();
    return currentRoute === route || currentRoute.startsWith(route + '/');
  }

  public isItemActive(item: NavItem): boolean {
    const current = this.activeRoute();
    const prefixes =
      item.matchPrefixes && item.matchPrefixes.length > 0
        ? item.matchPrefixes
        : [item.route];
    return prefixes.some(
      (prefix) => current === prefix || current.startsWith(prefix + '/'),
    );
  }

  public isInvoicesSectionActive(): boolean {
    return this.invoiceSubmenu.some((item) => this.isItemActive(item));
  }

  public toggleInvoices(): void {
    if (!this.isCollapsed()) {
      this.invoicesOpen = !this.invoicesOpen;
    }
  }

  public openMobile(): void {
    ngrxStore.dispatch({ type: '[UI] Set Mobile Sidebar', payload: true });
  }

  public closeMobile(): void {
    ngrxStore.dispatch({ type: '[UI] Set Mobile Sidebar', payload: false });
  }

  public navigateToItem(item: NavItem): void {
    if (!this.isAllowed(item.roles) || !item.route) {
      return;
    }
    this.router.navigate([item.route]);
    this.activeRoute.set(this.normalizeUrl(item.route));
    if (this.isMobileView()) {
      this.closeMobile();
    }
    ngrxStore.dispatch({ type: '[UI] Set Mobile Sidebar', payload: false });
  }

  public navigateTo(route: string): void {
    if (route) {
      this.router.navigate([route]);
      this.activeRoute.set(this.normalizeUrl(route));
      if (this.isMobileView()) {
        this.closeMobile();
      }
      ngrxStore.dispatch({ type: '[UI] Set Mobile Sidebar', payload: false });
    }
  }

  public isAllowed(itemRoles: string[]): boolean {
    const role = this.currentUser()?.role || 'User';
    if (role === 'SuperAdmin') return true;
    return itemRoles.includes(role);
  }

  public getBadge(item: NavItem): string | null {
    if (item.staticBadge) return item.staticBadge;
    if (item.dynamicBadge === 'invoicesCount')
      return this.state().invoices.length.toString();
    if (item.dynamicBadge === 'recurringCount')
      return this.getActiveRecurringCount().toString();
    if (item.dynamicBadge === 'paymentsCount')
      return this.state().payments.length.toString();
    if (item.dynamicBadge === 'customersCount')
      return this.state().customers.length.toString();
    return null;
  }

  public getActiveRecurringCount(): number {
    return this.state().recurringSchedules.filter((r) => r.status === 'active')
      .length;
  }

  public getNavItemClass(item: NavItem): string {
    const allowed = this.isAllowed(item.roles);
    const active = this.isItemActive(item);
    const layout = this.isCollapsed()
      ? 'justify-center px-2 py-3'
      : 'justify-between gap-2.5 px-3 py-2.5';

    if (!allowed) {
      return `${layout} opacity-40 cursor-not-allowed ${
        this.isLight() ? 'text-slate-400' : 'text-slate-500'
      }`;
    }
    if (active) {
      return `${layout} bg-gradient-to-r from-blue-600 to-indigo-600 text-white shadow-lg shadow-blue-500/30 font-semibold`;
    }
    return `${layout} ${
      this.isLight()
        ? 'text-slate-700 hover:bg-slate-100 hover:text-slate-900'
        : 'text-slate-300 hover:bg-slate-800 hover:text-white'
    }`;
  }

  public getBadgeClassForItem(item: NavItem): string {
    if (this.isItemActive(item)) {
      return 'bg-white/20 text-white';
    }
    return this.isLight()
      ? 'bg-slate-100 text-indigo-700 border border-slate-200'
      : 'bg-slate-800 text-indigo-300 border border-slate-700';
  }

  public getNavIconColor(item: NavItem, defaultColorClass: string): string {
    if (!this.isAllowed(item.roles)) return 'text-slate-400';
    if (this.isItemActive(item)) return 'text-white';
    return defaultColorClass;
  }

  public getItemClass(route: string, allowed: boolean): string {
    const isActive = this.isActive(route);
    if (!allowed) {
      return 'opacity-40 cursor-not-allowed';
    }
    if (isActive) {
      return 'bg-gradient-to-r from-blue-600 to-indigo-600 text-white shadow-lg shadow-blue-500/30 font-semibold';
    }
    return this.isLight()
      ? 'text-slate-700 hover:bg-slate-100 hover:text-slate-900'
      : 'text-slate-300 hover:bg-slate-800 hover:text-white';
  }

  public getBadgeClass(route: string): string {
    const isActive = this.isActive(route);
    if (isActive) {
      return 'bg-white/20 text-white';
    }
    return this.isLight()
      ? 'bg-slate-100 text-indigo-700 border border-slate-200'
      : 'bg-slate-800 text-indigo-300 border border-slate-700';
  }

  public getIconColor(route: string, allowed: boolean): string {
    if (!allowed) return 'text-slate-400';
    if (this.isActive(route)) return 'text-white';
    return 'text-slate-400 group-hover:text-slate-600 dark:group-hover:text-slate-300';
  }

  // Hover handlers for collapsed mode tooltips
  public onItemHover(itemId: string): void {
    if (this.isCollapsed()) {
      this.hoveredItem.set(itemId);
      this.isHovering.set(true);
    }
  }

  public onItemLeave(): void {
    if (this.hoverTimeout) {
      clearTimeout(this.hoverTimeout);
    }
    this.hoverTimeout = setTimeout(() => {
      this.hoveredItem.set(null);
      this.isHovering.set(false);
    }, 200);
  }

  public isHovered(itemId: string): boolean {
    return this.hoveredItem() === itemId && this.isHovering();
  }
}
