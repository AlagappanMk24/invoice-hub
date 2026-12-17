// header.component.ts
import { Component, OnInit, OnDestroy, signal, HostListener, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import {
  LucideBell,
  LucideFileText,
  LucideMoon,
  LucideSun,
  LucideMenu,
  LucideX,
  LucidePanelLeftClose,
  LucidePanelLeftOpen,
} from '@lucide/angular';
import { AppState, ngrxStore } from '../../../state/ngrx-store';
import { AuthService } from '../../../features/auth/services/auth.service';
import { Router } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    LucideFileText,
    LucideMoon,
    LucideSun,
    LucideBell,
    LucideMenu,
    LucideX,
    LucidePanelLeftClose,
    LucidePanelLeftOpen,
  ],
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css'],
})
export class HeaderComponent implements OnInit, OnDestroy {
  public state = signal<AppState>(ngrxStore.getState());
  public isMobileView = signal<boolean>(
    typeof window !== 'undefined' ? window.innerWidth < 768 : false,
  );
  public showNotifMenu = false;
  public readonly auth = inject(AuthService);
  public readonly authUser = toSignal(this.auth.currentUser$, { initialValue: null });
  private readonly router = inject(Router);
  private unsubscribe?: () => void;

  ngOnInit(): void {
    this.unsubscribe = ngrxStore.subscribe((newState) => {
      this.state.set(newState);
    });
    this.updateViewportState();
  }

  ngOnDestroy(): void {
    if (this.unsubscribe) {
      this.unsubscribe();
    }
  }

  @HostListener('window:resize')
  public updateViewportState(): void {
    if (typeof window === 'undefined') return;
    const isMobile = window.innerWidth < 768;
    this.isMobileView.set(isMobile);
    if (!isMobile && this.state().mobileSidebarOpen) {
      ngrxStore.dispatch({ type: '[UI] Set Mobile Sidebar', payload: false });
    }
  }

  public isLight(): boolean {
    return this.state().theme === 'light';
  }

  public signOut(): void {
    this.auth.logout().subscribe(() => void this.router.navigate(['/login']));
  }

  public toggleTheme(): void {
    ngrxStore.dispatch({ type: '[UI] Toggle Theme' });
  }

  public toggleSidebar(): void {
    if (this.isMobileView()) {
      ngrxStore.dispatch({ type: '[UI] Toggle Mobile Sidebar' });
    } else {
      ngrxStore.dispatch({ type: '[UI] Toggle Sidebar' });
    }
  }

  public isSidebarExpanded(): boolean {
    return this.isMobileView()
      ? this.state().mobileSidebarOpen
      : !this.state().sidebarCollapsed;
  }

  public getToggleTitle(): string {
    if (this.isMobileView()) {
      return this.state().mobileSidebarOpen
        ? 'Close Navigation Menu'
        : 'Open Navigation Menu';
    }
    return this.state().sidebarCollapsed
      ? 'Expand Sidebar'
      : 'Collapse Sidebar';
  }
}
