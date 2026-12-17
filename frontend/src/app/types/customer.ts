export interface CustomerAddress {
  street: string;
  city: string;
  state: string;
  postalCode: string;
  country: string;
}

export interface Customer {
  id: string;
  name: string;
  companyName: string;
  customerName: string;
  contactName: string;
  email: string;
  phone: string;
  taxId?: string; // VAT/GST/EIN
  billingAddress: CustomerAddress;
  shippingAddress?: CustomerAddress;
  paymentTermsDays: number; // e.g. 15, 30, 60
  currencyPreference: string;
  status: 'active' | 'inactive';
  totalInvoiced: number;
  totalPaid: number;
  balanceOutstanding: number;
  createdAt: string;
}

export interface CompanyProfile {
  id: string;
  name: string;
  legalName: string;
  taxRegistrationNumber: string; // e.g. VAT / EIN
  email: string;
  phone: string;
  website?: string;
  logoUrl?: string;
  address: CustomerAddress;
  bankDetails: {
    bankName: string;
    accountName: string;
    accountNumber: string;
    routingNumber?: string;
    swiftBic?: string;
    iban?: string;
  };
  isDefault: boolean;
}
