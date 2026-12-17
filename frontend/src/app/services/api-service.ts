import { Invoice, InvoiceFilter } from '../features/invoices/interfaces/invoice.interface';
import { Customer } from '../types/customer';
import { PaymentRecord } from '../types/payment';
import { Injectable } from '@angular/core';

export interface EmailDraftRequest {
  invoiceNumber: string;
  clientName: string;
  amount: number;
  dueDate: string;
  tone: string;
}

export interface EmailDraftResponse {
  subject: string;
  body: string;
}

@Injectable({
  providedIn: 'root' // This makes it available globally
})

export class ApiService {
  private static getHeaders(token?: string) {
    return {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${token || 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.simulated_jwt'}`,
      'X-Requested-With': 'XMLHttpRequest',
      'X-Client-Version': '1.0.0-dotnet9',
    };
  }

  public static async getInvoices(filter?: InvoiceFilter): Promise<Invoice[]> {
    // Artificial 200ms network latency to simulate real ASP.NET Web API endpoint GET /api/v1/invoices
    await new Promise((resolveDelay) => setTimeout(resolveDelay, 200));
    return [];
  }

  public static async parseInvoiceDocument(fileData: string, fileName?: string) {
    try {
      const invoiceParseResponse = await fetch('/api/ai/parse-invoice', {
        method: 'POST',
        headers: this.getHeaders(),
        body: JSON.stringify({ fileData, fileName }),
      });
      if (!invoiceParseResponse.ok) throw new Error(`HTTP error ${invoiceParseResponse.status}`);
      return await invoiceParseResponse.json();
    } catch (parseInvoiceError) {
      console.warn('Backend API parse fallback:', parseInvoiceError);
      return { success: false, error: 'Could not connect to parsing server endpoint' };
    }
  }

 async generateEmailDraft(request: EmailDraftRequest): Promise<EmailDraftResponse | null> {
    // Simulate API call
    return new Promise((resolve) => {
      setTimeout(() => {
        resolve({
          subject: `[Action Required] Invoice #${request.invoiceNumber} - ${request.clientName}`,
          body: `Dear ${request.clientName},\n\nWe hope this email finds you well.\n\nPlease find attached invoice #${request.invoiceNumber} for ${request.amount.toFixed(2)} due on ${request.dueDate}.\n\nIf you have any questions, please don't hesitate to reach out.\n\nBest regards,\nApex Billing Team`,
        });
      }, 1500);
    });
  }
}
