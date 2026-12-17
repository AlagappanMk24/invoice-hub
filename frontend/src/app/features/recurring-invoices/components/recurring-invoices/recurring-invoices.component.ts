import { Component, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AppState, ngrxStore } from '@app/state/ngrx-store';
import { RecurringFrequency, RecurringSchedule } from '../../interfaces/recurring-schedule.interface';
import {
  LucideRefreshCw,
  LucideCirclePlus,
  LucidePause,
  LucidePlay,
} from '@lucide/angular';

@Component({
  selector: 'app-recurring-invoices',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    LucideRefreshCw,
    LucideCirclePlus,
    LucidePause,
    LucidePlay,
  ],
  templateUrl: './recurring-invoices.component.html',
  styleUrls: ['./recurring-invoices.component.css'],
})
export class RecurringInvoicesComponent implements OnInit, OnDestroy {
  public state = signal<AppState>(ngrxStore.getState());
  public showModal = false;
  public customerId = '';
  public frequency: RecurringFrequency = 'monthly';
  public startDate = new Date().toISOString().slice(0, 10);
  public amount = 2500;
  public autoSend = true;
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

  public openAddModal(): void {
    const custs = this.state().customers;
    this.customerId = custs[0]?.id || '';
    this.showModal = true;
  }

  public handleToggleStatus(id: string, currentStatus: string): void {
    const nextStatus = currentStatus === 'active' ? 'paused' : 'active';
    ngrxStore.dispatch({
      type: '[Recurring] Toggle Status',
      payload: { id, status: nextStatus },
    });
  }

  public handleCreateSchedule(): void {
    const custs = this.state().customers;
    const cust = custs.find((c) => c.id === this.customerId) || custs[0];
    if (!cust) return;

    const newRec: RecurringSchedule = {
      id: `rec-${Date.now()}`,
      scheduleCode: `REC-${Math.floor(100 + Math.random() * 900)}`,
      scheduleName: `${this.frequency.toUpperCase()} Subscription - ${cust.companyName || cust.name}`,
      customerId: cust.id,
      customerName: cust.companyName || cust.name,
      frequency: this.frequency,
      startDate: this.startDate,
      nextRunDate: this.startDate,
      status: 'active',
      templateInvoice: {
        items: [
          {
            id: 'itm-rec',
            description: `Automated ${this.frequency} SLA Subscription`,
            quantity: 1,
            unitPrice: this.amount,
            taxRate: 8.25,
            amount: this.amount,
          },
        ],
        currency: 'USD',
      },
      autoSendEmail: this.autoSend,
      timesGenerated: 0,
      amountPerPeriod: this.amount * 1.0825,
    };

    ngrxStore.dispatch({ type: '[Recurring] Add Schedule', payload: newRec });
    this.showModal = false;
  }
}
