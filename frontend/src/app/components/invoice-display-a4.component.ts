
import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';
import { InvoiceService } from '../features/invoices/services/invoice.service';
import { Invoice } from '../features/invoices/interfaces/invoice.interface';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-invoice-display-a4',
  imports: [CommonModule],
  standalone: true,
  templateUrl: './invoice-display-a4.component.html',
  styleUrls: ['./invoice-display-a4.component.css']
})
export class InvoiceDisplayA4Component implements OnInit, OnDestroy {
  public invoice: Invoice | null = null;
  public isA4SheetMode: boolean = true;
  public estimatedPages: number = 1;
  private sub: Subscription | null = null;

  constructor(private invoiceService: InvoiceService) {}

getItemList(inv: Invoice | null): any[] {
    if (!inv) return [];
    return inv.items || (inv as any).lineItems || [];
  }

  ngOnInit(): void {
    this.sub = this.invoiceService.getInvoices().subscribe((invoices) => {
      const active = invoices.find((i) => i.id === 'inv-005') || invoices[0];
      this.invoice = active;
      if (active) {
        this.estimatedPages = Math.max(1, Math.ceil((380 + this.getItemList(active).length * 42 + 280) / 880));
      }
    });
  }

  ngOnDestroy(): void {
    if (this.sub) this.sub.unsubscribe();
  }

  toggleA4Mode(): void {
    this.isA4SheetMode = !this.isA4SheetMode;
  }

  loadMultiPageDemo(): void {
    this.sub = this.invoiceService.getInvoices().subscribe((invoices) => {
      const multi = invoices.find((i) => i.id === 'inv-005');
      if (multi) {
        this.invoice = multi;
        this.estimatedPages = Math.max(1, Math.ceil((380 + this.getItemList(multi).length * 42 + 280) / 880));
      }
    });
  }

  triggerPrint(): void {
    window.print();
  }

  goBack(): void {
    console.log('Navigating back in Angular app');
  }
}
