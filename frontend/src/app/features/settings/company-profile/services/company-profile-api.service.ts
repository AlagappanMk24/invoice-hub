import { Injectable, inject } from '@angular/core';
import { map, Observable } from 'rxjs';
import { FeatureApiClient } from '@app/core/services/feature-api-client.service';
import { CompanyProfile } from '@app/types/customer';

@Injectable({ providedIn: 'root' })
export class CompanyProfileApiService {
  private readonly api = inject(FeatureApiClient);

  get(): Observable<CompanyProfile> {
    return this.api.getSettings<CompanyProfile>('settings/company').pipe(map((result) => result.data));
  }

  update(profile: CompanyProfile): Observable<CompanyProfile> {
    return this.api.updateSettings('settings/company', profile).pipe(map((result) => result.data));
  }
}
