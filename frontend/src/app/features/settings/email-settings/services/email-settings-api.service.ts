import { Injectable, inject } from '@angular/core';
import { map, Observable } from 'rxjs';
import { FeatureApiClient } from '@app/core/services/feature-api-client.service';
import { EmailSettings } from '@app/types/settings';

@Injectable({ providedIn: 'root' })
export class EmailSettingsApiService {
  private readonly api = inject(FeatureApiClient);

  get(): Observable<EmailSettings> {
    return this.api.getSettings<EmailSettings>('settings/email').pipe(map((result) => result.data));
  }

  update(settings: EmailSettings): Observable<EmailSettings> {
    return this.api.updateSettings('settings/email', settings).pipe(map((result) => result.data));
  }
}
