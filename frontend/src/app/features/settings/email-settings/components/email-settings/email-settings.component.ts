import { Component, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AppState, ngrxStore } from '@app/state/ngrx-store';
import { EmailSettings, EmailTemplate } from '@app/types/settings';
import { LucideMail, LucideSave, LucideCircleCheck } from '@lucide/angular';

@Component({
  selector: 'app-email-settings',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    LucideMail,
    LucideSave,
    LucideCircleCheck,
  ],
  templateUrl: './email-settings.component.html',
  styleUrls: ['./email-settings.component.css'],
})
export class EmailSettingsComponent implements OnInit, OnDestroy {
  public state = signal<AppState>(ngrxStore.getState());
  public emailSettings: EmailSettings = ngrxStore.getState().emailSettings;
  public selectedTemplateId =
    ngrxStore.getState().emailSettings.templates[0]?.id || 'tpl-1';
  public savedSuccess = false;
  private unsubscribe?: () => void;

  // Added placeholder properties to fix template compiler diagnostics
  public customerName = '';
  public invoiceNumber = '';
  public grandTotal = '';
  public balanceDue = '';
  public dueDate = '';
  public paymentUrl = '';

  ngOnInit(): void {
    this.unsubscribe = ngrxStore.subscribe((newState) => {
      this.state.set(newState);
      this.emailSettings = newState.emailSettings;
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

  public getSelectedTemplate(): EmailTemplate | undefined {
    return (
      this.emailSettings.templates.find(
        (t) => t.id === this.selectedTemplateId,
      ) || this.emailSettings.templates[0]
    );
  }

  public handleSave(): void {
    ngrxStore.dispatch({
      type: '[Settings] Update Email Settings',
      payload: this.emailSettings,
    });
    this.savedSuccess = true;
    setTimeout(() => (this.savedSuccess = false), 2500);
  }
}
