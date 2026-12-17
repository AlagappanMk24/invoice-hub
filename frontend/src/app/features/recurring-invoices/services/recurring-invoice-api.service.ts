import { Injectable, inject } from '@angular/core';
import { map, Observable } from 'rxjs';
import { FeatureApiClient } from '@app/core/services/feature-api-client.service';
import { RecurringSchedule } from '../models/recurring-schedule.model';

@Injectable({ providedIn: 'root' })
export class RecurringInvoiceApiService {
  private readonly api = inject(FeatureApiClient);

  list(search?: string): Observable<RecurringSchedule[]> {
    return this.api.list<RecurringSchedule>('recurring-schedules', search).pipe(
      map((records) => records.map(({ id, data }) => ({ ...data, id }))),
    );
  }

  create(schedule: RecurringSchedule): Observable<RecurringSchedule> {
    const { id, ...data } = schedule;
    return this.api.create<Omit<RecurringSchedule, 'id'>>('recurring-schedules', data).pipe(
      map((result) => ({ ...result.data, id: result.id || id })),
    );
  }

  update(schedule: RecurringSchedule): Observable<RecurringSchedule> {
    return this.api.update('recurring-schedules', schedule.id, schedule).pipe(
      map((result) => ({ ...result.data, id: result.id })),
    );
  }
}
