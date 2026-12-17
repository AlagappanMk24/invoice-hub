export interface TaxRate {
  id: string;
  name: string; // e.g., "Standard VAT", "Sales Tax - NY", "GST 18%"
  rate: number; // percentage, e.g. 20 for 20%
  code: string; // e.g. "VAT20", "NY_SALES"
  description?: string;
  isCompound: boolean;
  isDefault: boolean;
  isActive: boolean;
}

export interface DiscountRule {
  id: string;
  name: string; // e.g., "Early Payment 2/10 Net 30", "Volume VIP 10%"
  type: 'percentage' | 'fixed';
  value: number;
  code?: string;
  minAmountRequirement?: number;
  description?: string;
  isActive: boolean;
}

export interface TaxDiscountSettings {
  enableLineItemTax: boolean;
  enableLineItemDiscount: boolean;
  enableOverallTax: boolean;
  enableOverallDiscount: boolean;
}
