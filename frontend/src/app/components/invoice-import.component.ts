// import { Component, OnInit, signal, inject } from '@angular/core';
// import { CommonModule } from '@angular/common';
// import { ActivatedRoute, Router, RouterModule } from '@angular/router';
// import { InvoiceService } from '../features/invoices/services/invoice.service';
// import { Invoice } from '../features/invoices/interfaces/invoice.interface';
// import { SendInvoiceDialogComponent } from '../features/invoices/components/send-invoice-dialog/send-invoice-dialog.component';


// @Component({
//   selector: 'app-invoice-display',
//   standalone: true,
//   imports: [CommonModule, RouterModule, SendInvoiceDialogComponent],
//   templateUrl: './invoice-display.component.html',
//   styleUrls: ['./invoice-display.component.css']
// })
// export class InvoiceDisplayComponent implements OnInit {
//   private invoiceService = inject(InvoiceService);
//   private route = inject(ActivatedRoute);
//   private router = inject(Router);

//   public invoice = signal<Invoice | null>(null);
//   public isLoading = signal<boolean>(true);
//   public errorMessage = signal<string | null>(null);
//   public successMessage = signal<string | null>(null);

//   public isSendDialogOpen = signal<boolean>(false);

//   ngOnInit(): void {
//     this.route.params.subscribe((params) => {
//       const id = +params['id'];
//       if (id) {
//         this.loadInvoice(id);
//       } else {
//         this.errorMessage.set('No valid invoice ID provided.');
//         this.isLoading.set(false);
//       }
//     });
//   }

//   public loadInvoice(id: string | number): void {
//     this.isLoading.set(true);
//     this.errorMessage.set(null);

//     this.invoiceService.getInvoiceById(id).subscribe({
//       next: (data: Invoice) => {
//         this.invoice.set(data);
//         this.isLoading.set(false);
//       },
//       error: (err) => {
//         this.isLoading.set(false);
//         this.errorMessage.set(err?.message || 'Failed to load invoice details.');
//       }
//     });
//   }

//   public printInvoice(): void {
//     window.print();
//   }

//   public downloadPdf(): void {
//     const inv = this.invoice();
//     if (!inv) return;

//     this.invoiceService.downloadInvoicePdf(inv.id).subscribe({
//       next: (blob: Blob) => {
//         const url = window.URL.createObjectURL(blob);
//         const a = document.createElement('a');
//         a.href = url;
//         a.download = `Invoice_${inv.invoiceNumber}.pdf`;
//         a.click();
//         window.URL.revokeObjectURL(url);
//       },
//       error: () => this.errorMessage.set('Error generating PDF download.')
//     });
//   }

//   public openSendDialog(): void {
//     this.isSendDialogOpen.set(true);
//   }

//   public closeSendDialog(): void {
//     this.isSendDialogOpen.set(false);
//   }

//   public onInvoiceSent(): void {
//     this.showSuccess('Invoice email dispatched successfully.');
//     this.closeSendDialog();
//     if (this.invoice()) {
//       this.loadInvoice(this.invoice()!.id);
//     }
//   }

//   public editInvoice(): void {
//     const inv = this.invoice();
//     if (inv) {
//       this.router.navigate(['/invoices/edit', inv.id]);
//     }
//   }

//   public duplicateInvoice(): void {
//     const inv = this.invoice();
//     if (!inv) return;
//     if (confirm('Duplicate this invoice?')) {
//       this.invoiceService.duplicateInvoice(inv.id).subscribe({
//         next: () => {
//           this.showSuccess('Invoice duplicated successfully.');
//           this.router.navigate(['/invoices']);
//         },
//         error: () => this.errorMessage.set('Failed to duplicate invoice.')
//       });
//     }
//   }

//   public deleteInvoice(): void {
//     const inv = this.invoice();
//     if (!inv) return;
//     if (confirm('Are you sure you want to delete this invoice?')) {
//       this.invoiceService.deleteInvoice(inv.id).subscribe({
//         next: () => {
//           this.router.navigate(['/invoices']);
//         },
//         error: () => this.errorMessage.set('Failed to delete invoice.')
//       });
//     }
//   }

//   public updateStatus(status: string): void {
//     const inv = this.invoice();
//     if (!inv) return;

//     this.invoiceService.updateInvoiceStatus(inv.id, { invoiceStatus: status }).subscribe({
//       next: (updated) => {
//         this.invoice.set(updated);
//         this.showSuccess(`Invoice status updated to ${status}.`);
//       },
//       error: () => this.errorMessage.set('Failed to update invoice status.')
//     });
//   }

//   public backToList(): void {
//     this.router.navigate(['/invoices']);
//   }

//   private showSuccess(msg: string): void {
//     this.successMessage.set(msg);
//     setTimeout(() => this.successMessage.set(null), 4000);
//   }
// }
