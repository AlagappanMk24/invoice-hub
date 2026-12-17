import { CreditNoteStatus } from '../models/credit-note.model';

export interface CreditNoteFilter {
  searchTerm: string;
  status: CreditNoteStatus | 'all';
}