import { Component, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
import { CommonModule } from '@angular/common';
import { InvoiceSummary } from '../../../invoices/models/invoice.model';
import { InvoiceService } from '../../../invoices/services/invoice.service';
import { Invoice } from '../../../invoices/interfaces/invoice-api.interface';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css'],
})
export class DashboardComponent implements OnInit {
  public summary$: Observable<InvoiceSummary>;
  public invoices$: Observable<Invoice[]>;

  constructor(private invoiceService: InvoiceService) {
    this.summary$ = this.invoiceService.calculateSummary();
    this.invoices$ = this.invoiceService.getInvoices();
  }

  ngOnInit(): void {}

  public getStatusString(status: any): string {
    return String(status || '').toLowerCase();
  }
}
