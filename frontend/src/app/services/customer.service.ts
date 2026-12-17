import { Injectable } from "@angular/core";
import { BehaviorSubject, Observable, of } from "rxjs";
import { Customer } from "../types/customer";


@Injectable({
  providedIn: 'root'
})
export class CustomerService {
private customersSubject = new BehaviorSubject<Customer[]>([
    {
      id: 'cust-1',
      name: 'GlobalTech Industries',
      companyName: 'GlobalTech Corp',
      customerName: 'John Smith',
      contactName: 'John Smith',
      email: 'accounts@globaltech.io',
      phone: '+1 (555) 234-5678',
      taxId: 'US987654321',
      billingAddress: {
        street: '500 Enterprise Blvd',
        city: 'Austin',
        state: 'TX',
        postalCode: '78701',
        country: 'USA'
      },
      paymentTermsDays: 30,
      currencyPreference: 'USD',
      totalInvoiced: 48500,
      totalPaid: 36000,
      balanceOutstanding: 12500,
      status: 'active',
      createdAt: '2024-01-15'
    },
    {
      id: 'cust-2',
      name: 'Apex Digital Solutions',
      companyName: 'Apex Digital LLC',
      customerName: 'Jane Doe',
      contactName: 'Jane Doe',
      email: 'billing@apexdigital.com',
      phone: '+1 (555) 876-5432',
      taxId: 'US123456789',
      billingAddress: {
        street: '1200 Market Street',
        city: 'San Francisco',
        state: 'CA',
        postalCode: '94102',
        country: 'USA'
      },
      paymentTermsDays: 15,
      currencyPreference: 'USD',
      totalInvoiced: 18200,
      totalPaid: 18200,
      balanceOutstanding: 0,
      status: 'active',
      createdAt: '2024-02-01'
    }
  ]);

  public customers$: Observable<Customer[]> = this.customersSubject.asObservable();

  public getCustomers(): Observable<Customer[]> {
    return this.customers$;
  }

  public addCustomer(customer: Omit<Customer, 'id' | 'totalInvoiced' | 'totalPaid' | 'createdAt'>): Observable<Customer> {
    const newCustomer: Customer = {
      ...customer,
      id: `cust-${Date.now()}`,
      totalInvoiced: 0,
      totalPaid: 0,
      createdAt: new Date().toISOString().split('T')[0]
    };
    const current = this.customersSubject.getValue();
    this.customersSubject.next([...current, newCustomer]);
    return of(newCustomer);
  }

  public updateCustomer(customer: Customer): Observable<Customer> {
    const current = this.customersSubject.getValue();
    const updatedList = current.map(c => c.id === customer.id ? { ...c, ...customer } : c);
    this.customersSubject.next(updatedList);
    return of(customer);
  }
}
