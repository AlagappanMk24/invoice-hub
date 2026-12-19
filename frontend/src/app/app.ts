// app/app.ts
import {
  Component,
  OnInit,
  OnDestroy,
  DestroyRef,
  inject,
  signal,
} from '@angular/core';
import { CommonModule, DOCUMENT } from '@angular/common';
import { RouterOutlet, RouterModule } from '@angular/router';
import { HeaderComponent } from './core/layout/header/header.component';
import { AppState, ngrxStore } from './state/ngrx-store';
import { SidebarComponent } from './core/layout/sidebar/sidebar.component';
import { Router, NavigationEnd } from '@angular/router';
import { filter, take } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RedirectOverlayService } from './shared/services/redirect-overlay.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    RouterOutlet,
    RouterModule,
    HeaderComponent,
    SidebarComponent,
  ],
  templateUrl: './app.html',
  styleUrls: ['./app.css'],
})
export class AppComponent implements OnInit, OnDestroy {
  private readonly document = inject(DOCUMENT);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  public isAuthPage = signal(false);
  public state = signal<AppState>(ngrxStore.getState());
  private unsubscribe?: () => void;

  public readonly overlay: RedirectOverlayService = inject(
    RedirectOverlayService,
  );

  ngOnInit(): void {
    this.updateAuthPage(this.router.url);
    this.router.events
      .pipe(
        filter(
          (event): event is NavigationEnd => event instanceof NavigationEnd,
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((event) => this.updateAuthPage(event.urlAfterRedirects));

    this.applyTheme(this.state().theme);
    this.unsubscribe = ngrxStore.subscribe((newState) => {
      this.state.set(newState);
      this.applyTheme(newState.theme);
    });

    this.router.events
      .pipe(
        filter(
          (event): event is NavigationEnd => event instanceof NavigationEnd,
        ),
        take(1), // only the first navigation
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe(() => this.removeBootLoader());
  }

  private updateAuthPage(url: string): void {
    this.isAuthPage.set(
      /^\/(landing|login|register|verify-otp|forgot-password|reset-password|auth\/callback)(\/|\?|$)/.test(
        url,
      ),
    );
  }

  private applyTheme(theme: AppState['theme']): void {
    const root = this.document.documentElement;
    root.classList.toggle('theme-light', theme === 'light');
    root.classList.toggle('theme-dark', theme === 'dark');
    root.classList.toggle('dark', theme === 'dark');
  }

  ngOnDestroy(): void {
    if (this.unsubscribe) {
      this.unsubscribe();
    }
  }

  public isLight(): boolean {
    return this.state().theme === 'light';
  }

  private removeBootLoader(): void {
    const loader = this.document.getElementById('app-boot-loader');
    if (!loader) return;
    loader.classList.add('is-hidden');
    // Remove from DOM after the fade completes so it doesn't block clicks.
    setTimeout(() => loader.remove(), 350);
  }
}
