import { QuoteStatus } from '../models/quote.model';

export interface QuoteFilter {
  searchTerm: string;
  status: QuoteStatus | 'all';
}
