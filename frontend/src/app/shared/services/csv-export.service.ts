import { Invoice } from '../../features/invoices/interfaces/invoice.interface';
import { Customer } from '../../types/customer';
import { PaymentRecord } from '../../types/payment';

export const exportToCsv = (filename: string, rows: object[]) => {
  if (!rows || !rows.length) return;
  const separator = ',';
  const keys = Object.keys(rows[0]);
  const csvContent =
    keys.join(separator) +
    '\n' +
    rows
      .map((row) => {
        return keys
          .map((k) => {
            let cell = (row as any)[k] === null || (row as any)[k] === undefined ? '' : (row as any)[k];
            cell = cell instanceof Date ? cell.toLocaleString() : cell.toString();
            cell = cell.replace(/"/g, '""');
            if (cell.search(/("|,|\n)/g) >= 0) {
              cell = `"${cell}"`;
            }
            return cell;
          })
          .join(separator);
      })
      .join('\n');

  const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
  const link = document.createElement('a');
  if (link.download !== undefined) {
    const url = URL.createObjectURL(blob);
    link.setAttribute('href', url);
    link.setAttribute('download', `${filename}.csv`);
    link.style.visibility = 'hidden';
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
  }
};

export const exportInvoicesToCsv = (invoices: Invoice[]) => {
  const formatted = invoices.map((inv) => ({
    InvoiceNumber: inv.invoiceNumber,
    CustomerName: inv.customerName,
    CustomerEmail: inv.customerEmail,
    IssueDate: inv.issueDate,
    DueDate: inv.dueDate,
    Status: inv.status.toUpperCase(),
    Currency: inv.currency,
    Subtotal: inv.subtotal,
    TaxTotal: inv.taxTotal,
    DiscountTotal: inv.discountTotal,
    GrandTotal: inv.grandTotal,
    AmountPaid: inv.amountPaid,
    BalanceDue: inv.balanceDue,
  }));
  exportToCsv(`Invoices_Report_${new Date().toISOString().slice(0, 10)}`, formatted);
};

export const exportCustomersToCsv = (customers: Customer[]) => {
  const formatted = customers.map((c) => ({
    CompanyName: c.companyName,
    ContactName: c.contactName,
    Email: c.email,
    Phone: c.phone,
    TaxId: c.taxId || 'N/A',
    Status: c.status,
    TotalInvoiced: c.totalInvoiced,
    TotalPaid: c.totalPaid,
    Outstanding: c.balanceOutstanding,
  }));
  exportToCsv(`Customers_Directory_${new Date().toISOString().slice(0, 10)}`, formatted);
};

export const exportPaymentsToCsv = (payments: PaymentRecord[]) => {
  const formatted = payments.map((p) => ({
    PaymentNumber: p.paymentNumber,
    InvoiceNumber: p.invoiceNumber,
    CustomerName: p.customerName,
    Amount: p.amount,
    PaymentDate: p.paymentDate,
    PaymentMethod: p.paymentMethod,
    ReferenceNumber: p.referenceNumber,
    Status: p.status,
  }));
  exportToCsv(`Payments_Ledger_${new Date().toISOString().slice(0, 10)}`, formatted);
};

export const printInvoiceDocument = (invoice: Invoice) => {
  window.print();
};
