// state/ngrx-store.ts
import {
  Invoice,
  InvoiceStatus,
  InvoiceFilter,
} from '../features/invoices/interfaces/invoice.interface';
import { RecurringSchedule } from '../features/recurring-invoices/interfaces/recurring-schedule.interface';
import { Customer, CompanyProfile } from '../types/customer';
import { PaymentRecord } from '../types/payment';
import { TaxRate, DiscountRule, TaxDiscountSettings } from '../types/tax';
import {
  InvoiceSettings,
  EmailSettings,
  AuditLogEntry,
} from '../types/settings';
import { AuthState } from '../types/auth';
import {
  INITIAL_COMPANY,
  INITIAL_INVOICES,
  INITIAL_CUSTOMERS,
  INITIAL_PAYMENTS,
  INITIAL_RECURRING,
  INITIAL_TAX_RATES,
  INITIAL_DISCOUNT_RULES,
  INITIAL_TAX_DISCOUNT_SETTINGS,
  INITIAL_SETTINGS,
  INITIAL_EMAIL_SETTINGS,
  INITIAL_AUDIT_LOGS,
} from '../services/mock-data';

// --- NgRx Action Types ---
export type ActionType =
  | '[Auth] Logout'
  | '[Invoice] Load Invoices'
  | '[Invoice] Add Invoice'
  | '[Invoice] Update Invoice'
  | '[Invoice] Delete Invoice'
  | '[Invoice] Set Filter'
  | '[Customer] Add Customer'
  | '[Customer] Update Customer'
  | '[Payment] Record Payment'
  | '[Recurring] Add Schedule'
  | '[Recurring] Toggle Status'
  | '[Tax] Add Tax Rate'
  | '[Tax] Toggle Tax Rate Active'
  | '[Tax] Add Discount Rule'
  | '[Tax] Toggle Discount Rule Active'
  | '[Tax] Update Tax Discount Settings'
  | '[Settings] Update Invoice Settings'
  | '[Settings] Update Email Settings'
  | '[SignalR] New Event Received'
  | '[UI] Toggle Theme'
  | '[UI] Toggle Sidebar'
  | '[UI] Set Sidebar Collapsed'
  | '[UI] Toggle Mobile Sidebar'
  | '[UI] Set Mobile Sidebar';

export interface Action {
  type: ActionType;
  payload?: any;
}

export interface SignalREvent {
  id: string;
  timestamp: string;
  title: string;
  message: string;
  type: 'info' | 'success' | 'warning' | 'error';
  entityId?: string;
}

export interface AppState {
  auth: AuthState;
  company: CompanyProfile;
  invoices: Invoice[];
  filter: InvoiceFilter;
  customers: Customer[];
  payments: PaymentRecord[];
  recurringSchedules: RecurringSchedule[];
  taxRates: TaxRate[];
  discountRules: DiscountRule[];
  taxDiscountSettings: TaxDiscountSettings;
  invoiceSettings: InvoiceSettings;
  emailSettings: EmailSettings;
  auditLogs: AuditLogEntry[];
  signalrConnected: boolean;
  signalrEvents: SignalREvent[];
  theme: 'dark' | 'light';
  sidebarCollapsed: boolean;
  mobileSidebarOpen: boolean;
}

const INITIAL_APP_STATE: AppState = {
  theme: 'light',
  sidebarCollapsed: false,
  mobileSidebarOpen: false,
  auth: {
    isAuthenticated: false,
    user: null,
    token: null,
  },
  company: INITIAL_COMPANY,
  invoices: INITIAL_INVOICES,
  filter: {
    pageNumber: 1,
    pageSize: 10,
    searchQuery: '',
    status: 'all',
    customerId: 'all',
  },
  customers: INITIAL_CUSTOMERS,
  payments: INITIAL_PAYMENTS,
  recurringSchedules: INITIAL_RECURRING,
  taxRates: INITIAL_TAX_RATES,
  discountRules: INITIAL_DISCOUNT_RULES,
  taxDiscountSettings: INITIAL_TAX_DISCOUNT_SETTINGS,
  invoiceSettings: INITIAL_SETTINGS,
  emailSettings: INITIAL_EMAIL_SETTINGS,
  auditLogs: INITIAL_AUDIT_LOGS,
  signalrConnected: true,
  signalrEvents: [
    {
      id: 'sig-1',
      timestamp: new Date().toLocaleTimeString(),
      title: 'SignalR Hub Connected',
      message:
        'Established WebSocket connection to ASP.NET Core SignalR /hubs/invoice',
      type: 'info',
    },
    {
      id: 'sig-2',
      timestamp: new Date().toLocaleTimeString(),
      title: 'Client Payment Received',
      message: 'Payment $12,000 for INV-2026-002 processed via Chase Wire',
      type: 'success',
    },
  ]
};

// --- NgRx-like Reactive Store implementation ---
class NgRxStore {
  private state: AppState = INITIAL_APP_STATE;
  private listeners: Array<(state: AppState) => void> = [];

  public getState(): AppState {
    return { ...this.state };
  }

  public subscribe(listener: (state: AppState) => void): () => void {
    this.listeners.push(listener);
    // Immediately emit current state
    listener(this.getState());
    return () => {
      this.listeners = this.listeners.filter((l) => l !== listener);
    };
  }

  public dispatch(action: Action): void {
    this.state = this.reducer(this.state, action);
    this.notify();
  }

  private notify(): void {
    const currentState = this.getState();
    this.listeners.forEach((listener) => listener(currentState));
  }

  // --- Root Reducer ---
  private reducer(state: AppState, action: Action): AppState {
    switch (action.type) {
      case '[Auth] Logout': {
        return {
          ...state,
          auth: {
            isAuthenticated: false,
            user: null,
            token: null,
          },
        };
      }

      case '[Invoice] Add Invoice': {
        const newInvoice: Invoice = action.payload;
        const updatedInvoices = [newInvoice, ...state.invoices];
        return {
          ...state,
          invoices: updatedInvoices,
          auditLogs: [
            {
              id: `log-${Date.now()}`,
              timestamp: new Date().toISOString(),
              userEmail: state.auth.user?.email || 'system',
              userRole: state.auth.user?.role || 'User',
              action: 'CREATE_INVOICE',
              entityType: 'Invoice',
              entityId: newInvoice.invoiceNumber,
              ipAddress: '127.0.0.1',
              details: `Created invoice ${newInvoice.invoiceNumber} ($${newInvoice.grandTotal.toFixed(2)})`,
            },
            ...state.auditLogs,
          ],
          signalrEvents: [
            {
              id: `sig-${Date.now()}`,
              timestamp: new Date().toLocaleTimeString(),
              title: 'New Invoice Created',
              message: `${newInvoice.invoiceNumber} created for ${newInvoice.customerName} ($${newInvoice.grandTotal.toFixed(2)})`,
              type: 'success',
            },
            ...state.signalrEvents,
          ],
        };
      }

      case '[Invoice] Update Invoice': {
        const updatedInvoice: Invoice = action.payload;
        const updatedInvoices = state.invoices.map((inv) =>
          inv.id === updatedInvoice.id ? updatedInvoice : inv,
        );
        return {
          ...state,
          invoices: updatedInvoices,
          auditLogs: [
            {
              id: `log-${Date.now()}`,
              timestamp: new Date().toISOString(),
              userEmail: state.auth.user?.email || 'system',
              userRole: state.auth.user?.role || 'User',
              action: 'UPDATE_INVOICE',
              entityType: 'Invoice',
              entityId: updatedInvoice.invoiceNumber,
              ipAddress: '127.0.0.1',
              details: `Updated invoice ${updatedInvoice.invoiceNumber}`,
            },
            ...state.auditLogs,
          ],
        };
      }

      case '[Invoice] Delete Invoice': {
        const invId = action.payload;
        const remaining = state.invoices.filter((i) => i.id !== invId);
        return {
          ...state,
          invoices: remaining,
        };
      }

      case '[Invoice] Set Filter': {
        return {
          ...state,
          filter: { ...state.filter, ...action.payload },
        };
      }

      case '[Payment] Record Payment': {
        const newPayment: PaymentRecord = action.payload;
        const updatedInvoices = state.invoices.map((inv) => {
          if (inv.id === newPayment.invoiceId) {
            const newPaid = inv.amountPaid + newPayment.amount;
            const newBalance = Math.max(0, inv.grandTotal - newPaid);
            const newStatus: InvoiceStatus =
              newBalance === 0 ? 'paid' : 'partially_paid';
            return {
              ...inv,
              amountPaid: newPaid,
              balanceDue: newBalance,
              status: newStatus,
              updatedAt: new Date().toISOString(),
            };
          }
          return inv;
        });

        return {
          ...state,
          invoices: updatedInvoices,
          payments: [newPayment, ...state.payments],
          signalrEvents: [
            {
              id: `sig-${Date.now()}`,
              timestamp: new Date().toLocaleTimeString(),
              title: 'Payment Processed',
              message: `Received $${newPayment.amount.toFixed(2)} for ${newPayment.invoiceNumber} via ${newPayment.paymentMethod}`,
              type: 'success',
            },
            ...state.signalrEvents,
          ],
        };
      }

      case '[Customer] Add Customer': {
        const newCust: Customer = action.payload;
        return {
          ...state,
          customers: [newCust, ...state.customers],
        };
      }

      case '[Customer] Update Customer': {
        const updatedCust: Customer = action.payload;
        return {
          ...state,
          customers: state.customers.map((c) =>
            c.id === updatedCust.id ? updatedCust : c,
          ),
        };
      }

      case '[Recurring] Add Schedule': {
        const newRec: RecurringSchedule = action.payload;
        return {
          ...state,
          recurringSchedules: [newRec, ...state.recurringSchedules],
        };
      }

      case '[Recurring] Toggle Status': {
        const { id, status } = action.payload;
        return {
          ...state,
          recurringSchedules: state.recurringSchedules.map((r) =>
            r.id === id ? { ...r, status } : r,
          ),
        };
      }

      case '[Tax] Add Tax Rate': {
        return {
          ...state,
          taxRates: [...state.taxRates, action.payload],
        };
      }

      case '[Tax] Toggle Tax Rate Active': {
        const taxId = action.payload;
        return {
          ...state,
          taxRates: state.taxRates.map((t) =>
            t.id === taxId ? { ...t, isActive: !t.isActive } : t,
          ),
        };
      }

      case '[Tax] Add Discount Rule': {
        return {
          ...state,
          discountRules: [...state.discountRules, action.payload],
        };
      }

      case '[Tax] Toggle Discount Rule Active': {
        const ruleId = action.payload;
        return {
          ...state,
          discountRules: state.discountRules.map((d) =>
            d.id === ruleId ? { ...d, isActive: !d.isActive } : d,
          ),
        };
      }

      case '[Tax] Update Tax Discount Settings': {
        return {
          ...state,
          taxDiscountSettings: {
            ...state.taxDiscountSettings,
            ...action.payload,
          },
        };
      }

      case '[Settings] Update Invoice Settings': {
        return {
          ...state,
          invoiceSettings: { ...state.invoiceSettings, ...action.payload },
        };
      }

      case '[Settings] Update Email Settings': {
        return {
          ...state,
          emailSettings: { ...state.emailSettings, ...action.payload },
        };
      }

      case '[UI] Toggle Theme': {
        const nextTheme = state.theme === 'dark' ? 'light' : 'dark';
        return {
          ...state,
          theme: nextTheme,
        };
      }

      case '[UI] Toggle Sidebar': {
        return {
          ...state,
          sidebarCollapsed: !state.sidebarCollapsed,
        };
      }

      case '[UI] Set Sidebar Collapsed': {
        return {
          ...state,
          sidebarCollapsed: !!action.payload,
        };
      }

      case '[UI] Toggle Mobile Sidebar': {
        return {
          ...state,
          mobileSidebarOpen: !state.mobileSidebarOpen,
        };
      }

      case '[UI] Set Mobile Sidebar': {
        return {
          ...state,
          mobileSidebarOpen: !!action.payload,
        };
      }

      case '[SignalR] New Event Received': {
        return {
          ...state,
          signalrEvents: [action.payload, ...state.signalrEvents.slice(0, 19)],
        };
      }

      default:
        return state;
    }
  }

  // --- Helper state updater for UI View Navigation ---
  // public setActiveView(
  //   view: AppState['activeView'],
  //   selectedInvoiceId?: string | number | null,
  //   editingInvoiceId?: string | null,
  // ) {
  //   this.state = {
  //     ...this.state,
  //     activeView: view,
  //     mobileSidebarOpen: false,
  //     selectedInvoiceId:
  //       selectedInvoiceId !== undefined
  //         ? selectedInvoiceId
  //         : this.state.selectedInvoiceId,
  //     editingInvoiceId:
  //       editingInvoiceId !== undefined
  //         ? editingInvoiceId
  //         : this.state.editingInvoiceId,
  //   };
  //   this.notify();
  // }
}

export const ngrxStore = new NgRxStore();
