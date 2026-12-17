import { Injectable, inject } from '@angular/core';
import { map, Observable } from 'rxjs';
import { FeatureApiClient } from '@app/core/services/feature-api-client.service';
import { Customer } from '@app/types/customer';

@Injectable({ providedIn: 'root' })
export class CustomerApiService {
  private readonly api = inject(FeatureApiClient);

  list(search?: string): Observable<Customer[]> {
    return this.api.list<Customer>('customers', search).pipe(
      map((records) => records.map(({ id, data }) => ({ ...data, id }))),
    );
  }

  create(customer: Customer): Observable<Customer> {
    const { id, ...data } = customer;
    return this.api.create<Omit<Customer, 'id'>>('customers', data).pipe(
      map((result) => ({ ...result.data, id: result.id || id })),
    );
  }

  update(customer: Customer): Observable<Customer> {
    return this.api.update('customers', customer.id, customer).pipe(
      map((result) => ({ ...result.data, id: result.id })),
    );
  }

  delete(id: string): Observable<void> {
    return this.api.remove('customers', id);
  }
}
