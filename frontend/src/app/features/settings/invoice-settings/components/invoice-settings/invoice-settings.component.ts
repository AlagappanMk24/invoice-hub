import { Component, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AppState, ngrxStore } from '@app/state/ngrx-store';
import { InvoiceSettings } from '@app/types/settings';
import { LucideSettings, LucideSave, LucideCircleCheck } from '@lucide/angular';

@Component({
  selector: 'app-invoice-settings',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    LucideSettings,
    LucideSave,
    LucideCircleCheck,
  ],
  templateUrl: './invoice-settings.component.html',
  styleUrls: ['./invoice-settings.component.css'],
})
export class InvoiceSettingsComponent implements OnInit, OnDestroy {
  public state = signal<AppState>(ngrxStore.getState());
  public settings: InvoiceSettings = ngrxStore.getState().invoiceSettings;
  public savedSuccess = false;
  private unsubscribe?: () => void;

  ngOnInit(): void {
    this.unsubscribe = ngrxStore.subscribe((newState) => {
      this.state.set(newState);
      this.settings = newState.invoiceSettings;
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

  public handleSave(): void {
    ngrxStore.dispatch({
      type: '[Settings] Update Invoice Settings',
      payload: this.settings,
    });
    this.savedSuccess = true;
    setTimeout(() => (this.savedSuccess = false), 2500);
  }
}
