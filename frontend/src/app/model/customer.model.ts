export interface Customer {
  id: string;
  name: string;
  email: string;
  phone: string;
  companyName: string;
  taxId?: string;
  paymentTermsDays?: number;
  currencyPreference?: string;
  billingAddress: {
    street: string;
    city: string;
    state: string;
    zip: string;
    postalCode?: string;
    country: string;
  };
  totalInvoiced: number;
  totalPaid: number;
  status: 'active' | 'inactive';
  createdAt: string;
}

export interface CompanyProfile {
  id: string;
  name: string;
  legalName: string;
  email: string;
  phone: string;
  address: string;
  taxId: string;
  logoUrl?: string;
  bankName?: string;
  accountNumber?: string;
  routingNumber?: string;
  swiftCode?: string;
  defaultCurrency: string;
  defaultPaymentTerms: string; // e.g., 'Net 30'
}
