// layout/workspace-layout/workspace-layout.component.ts
import { ChangeDetectionStrategy, Component, OnDestroy, OnInit, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HeaderComponent } from '../header/header.component';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { AppState, ngrxStore } from '@app/state/ngrx-store';

@Component({
  selector: 'app-workspace-layout',
  standalone: true,
  imports: [RouterOutlet, HeaderComponent, SidebarComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
 <div
      class="app-shell h-screen flex flex-col overflow-hidden font-sans transition-colors print:h-auto print:overflow-visible"
      [class.theme-light]="state().theme === 'light'"
      [class.theme-dark]="state().theme === 'dark'"
      [class.dark]="state().theme === 'dark'"
    >
      <app-header class="no-print shrink-0"></app-header>
      <div class="flex flex-1 min-h-0 overflow-hidden print:overflow-visible">
        <app-sidebar class="no-print shrink-0"></app-sidebar>
        <main class="app-content flex-1 min-w-0 min-h-0 overflow-y-auto p-3 sm:p-6 lg:p-8 print:overflow-visible print:p-0">
          <div class="w-full min-w-0 max-w-7xl mx-auto">
            <router-outlet></router-outlet>
          </div>
        </main>
      </div>
    </div>
  `,
})
export class WorkspaceLayoutComponent implements OnInit, OnDestroy {
  public readonly state = signal<AppState>(ngrxStore.getState());
  private unsubscribe?: () => void;

  ngOnInit(): void {
    this.unsubscribe = ngrxStore.subscribe((newState) => {
      this.state.set(newState);
    });
  }

  ngOnDestroy(): void {
    this.unsubscribe?.();
  }
}