import { Injectable, inject } from '@angular/core';
import { map, Observable } from 'rxjs';
import { FeatureApiClient } from '@app/core/services/feature-api-client.service';
import { InvoiceSettings } from '@app/types/settings';

@Injectable({ providedIn: 'root' })
export class InvoiceSettingsApiService {
  private readonly api = inject(FeatureApiClient);

  get(): Observable<InvoiceSettings> {
    return this.api.getSettings<InvoiceSettings>('settings/invoice').pipe(map((result) => result.data));
  }

  update(settings: InvoiceSettings): Observable<InvoiceSettings> {
    return this.api.updateSettings('settings/invoice', settings).pipe(map((result) => result.data));
  }
}
