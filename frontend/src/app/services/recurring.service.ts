import { Injectable } from "@angular/core";
import { BehaviorSubject, Observable, of } from "rxjs";
import { RecurringSchedule } from '../features/recurring-invoices/interfaces/recurring-schedule.interface';

@Injectable({
  providedIn: 'root'
})
export class RecurringService {
private schedulesSubject = new BehaviorSubject<RecurringSchedule[]>([
    {
      id: 'rec-301',
      scheduleCode: 'REC-001',
      scheduleName: 'Monthly Retainer - Tech Support',
      customerId: 'cust-1',
      customerName: 'GlobalTech Industries',
      frequency: 'monthly',
      startDate: '2026-01-01',
      nextRunDate: '2026-09-01',
      lastRunDate: '2026-08-01',
      status: 'active',
      autoSendEmail: true,
      timesGenerated: 8,
      amountPerPeriod: 2750,
      templateInvoice: {
        currency: 'USD',
        items: [
          {
            id: 'item-rec-1',
            description: 'Tier-1 IT Infrastructure Maintenance',
            quantity: 1,
            unitPrice: 2500,
            taxRate: 10,
            amount: 2750
          }
        ]
      }
    }
  ]);

  public schedules$: Observable<RecurringSchedule[]> = this.schedulesSubject.asObservable();

  public getSchedules(): Observable<RecurringSchedule[]> {
    return this.schedules$;
  }

  public toggleScheduleStatus(id: string): Observable<boolean> {
    const current = this.schedulesSubject.getValue();
    const updated = current.map(s => {
      if (s.id === id) {
        return {
          ...s,
          status: (s.status === 'active' ? 'paused' : 'active') as 'active' | 'paused'
        };
      }
      return s;
    });
    this.schedulesSubject.next(updated);
    return of(true);
  }
}
