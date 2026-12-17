import { Injectable, inject } from '@angular/core';
import { map, Observable } from 'rxjs';
import { FeatureApiClient } from '@app/core/services/feature-api-client.service';
import { DiscountRule, TaxDiscountSettings, TaxRate } from '@app/types/tax';

@Injectable({ providedIn: 'root' })
export class TaxDiscountApiService {
  private readonly api = inject(FeatureApiClient);

  getSettings(): Observable<TaxDiscountSettings> {
    return this.api.getSettings<TaxDiscountSettings>('settings/tax-discount').pipe(map((result) => result.data));
  }

  updateSettings(settings: TaxDiscountSettings): Observable<TaxDiscountSettings> {
    return this.api.updateSettings('settings/tax-discount', settings).pipe(map((result) => result.data));
  }

  listRates(): Observable<TaxRate[]> {
    return this.api.list<TaxRate>('tax-rates').pipe(map((records) => records.map(({ id, data }) => ({ ...data, id }))));
  }

  saveRate(rate: TaxRate): Observable<TaxRate> {
    if (!rate.id) return this.api.create<Omit<TaxRate, 'id'>>('tax-rates', rate).pipe(map((item) => ({ ...item.data, id: item.id })));
    return this.api.update('tax-rates', rate.id, rate).pipe(map((item) => ({ ...item.data, id: item.id })));
  }

  listDiscountRules(): Observable<DiscountRule[]> {
    return this.api.list<DiscountRule>('discount-rules').pipe(map((records) => records.map(({ id, data }) => ({ ...data, id }))));
  }

  saveDiscountRule(rule: DiscountRule): Observable<DiscountRule> {
    if (!rule.id) return this.api.create<Omit<DiscountRule, 'id'>>('discount-rules', rule).pipe(map((item) => ({ ...item.data, id: item.id })));
    return this.api.update('discount-rules', rule.id, rule).pipe(map((item) => ({ ...item.data, id: item.id })));
  }
}
