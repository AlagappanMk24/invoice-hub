import { Injectable, inject } from '@angular/core';
import { map, Observable } from 'rxjs';
import { FeatureApiClient } from '@app/core/services/feature-api-client.service';
import { PaymentRecord } from '@app/types/payment';

@Injectable({ providedIn: 'root' })
export class PaymentApiService {
  private readonly api = inject(FeatureApiClient);

  list(search?: string): Observable<PaymentRecord[]> {
    return this.api.list<PaymentRecord>('payments', search).pipe(
      map((records) => records.map(({ id, data }) => ({ ...data, id }))),
    );
  }

  record(payment: PaymentRecord): Observable<PaymentRecord> {
    const { id, ...data } = payment;
    return this.api.create<Omit<PaymentRecord, 'id'>>('payments', data).pipe(
      map((result) => ({ ...result.data, id: result.id || id })),
    );
  }
}
