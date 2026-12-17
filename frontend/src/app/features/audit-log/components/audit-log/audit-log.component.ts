import { Component, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AppState, ngrxStore } from '@app/state/ngrx-store';
import { LucideShield, LucideSearch } from '@lucide/angular';

@Component({
  selector: 'app-audit-log',
  standalone: true,
imports: [CommonModule, FormsModule, LucideShield, LucideSearch],
  templateUrl: './audit-log.component.html',
  styleUrls: ['./audit-log.component.css'],
})

export class AuditLogComponent implements OnInit, OnDestroy {
  public state = signal<AppState>(ngrxStore.getState());
  public searchQuery = '';
  private unsubscribe?: () => void;

  ngOnInit(): void {
    this.unsubscribe = ngrxStore.subscribe((newState) => {
      this.state.set(newState);
    });
  }

  ngOnDestroy(): void {
    if (this.unsubscribe) {
      this.unsubscribe();
    }
  }

  public isLight(): boolean {
    return this.state().theme === 'light';
  }

  public filteredLogs() {
    const q = this.searchQuery.toLowerCase();
    return this.state().auditLogs.filter(
      (l) =>
        l.userEmail.toLowerCase().includes(q) ||
        l.action.toLowerCase().includes(q) ||
        l.details.toLowerCase().includes(q)
    );
  }
}