import { Injectable, inject } from '@angular/core';
import { map, Observable } from 'rxjs';
import { FeatureApiClient } from '@app/core/services/feature-api-client.service';
import { AuditEntry } from '../models/audit-entry.model';

@Injectable({ providedIn: 'root' })
export class AuditLogApiService {
  private readonly api = inject(FeatureApiClient);

  list(search?: string): Observable<AuditEntry[]> {
    return this.api.list<AuditEntry>('audit-logs', search).pipe(
      map((records) => records.map(({ id, data }) => ({ ...data, id }))),
    );
  }
}
