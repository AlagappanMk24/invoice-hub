export interface InvoiceTemplateConfig {
  templateId: string;
  templateName: 'classic' | 'modern' | 'minimal' | 'enterprise';
  primaryColor: string;
  companyLogoUrl: string;
  headerText: string;
  footerText: string;
  defaultTerms: string;
  defaultNotes: string;
  prefix: string; // e.g. "INV-2026-"
  nextSequenceNumber: number;
  defaultPaymentTermsDays: number; // e.g. 15, 30
  defaultTaxRate: number; // percentage, e.g. 10
  showTaxId: boolean;
  showPaymentQR: boolean;
}
