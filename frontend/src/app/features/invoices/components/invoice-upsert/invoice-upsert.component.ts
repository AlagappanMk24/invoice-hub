// components/invoice-upsert.component.ts
import { Component, OnInit, OnDestroy, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { AppState, ngrxStore } from '../../../../state/ngrx-store';
import { Invoice, InvoiceItem } from '../../interfaces/invoice.interface';
import { Customer } from '../../../../types/customer';
import {
  TaxRate,
  DiscountRule,
  TaxDiscountSettings,
} from '../../../../types/tax';

import {
  LucideFileText,
  LucidePlus,
  LucideTrash2,
  LucideSave,
  LucideSend,
  LucideArrowLeft,
  LucideDollarSign,
  LucideCalendar,
  LucideUser,
  LucidePercent,
  LucideSparkles,
  LucideCalculator,
  LucideEdit,
  LucideUserPlus,
  LucideBuilding2,
  LucideMail,
  LucidePhone,
  LucideMapPin,
} from '@lucide/angular';
import { CustomerUpsertDialogComponent } from '../../../customers/components/customer-upsert-dialog/customer-upsert-dialog.component';

@Component({
  selector: 'app-invoice-upsert',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    LucideFileText,
    LucidePlus,
    LucideTrash2,
    LucideSave,
    LucideSend,
    LucideArrowLeft,
    LucideSparkles,
    LucideCalculator,
    LucideEdit,
    LucideUserPlus,
    LucideBuilding2,
    LucideMail,
    LucidePhone,
    LucideMapPin,
    CustomerUpsertDialogComponent,
  ],
  templateUrl: './invoice-upsert.component.html',
  styleUrls: ['./invoice-upsert.component.css'],
})
export class InvoiceUpsertComponent implements OnInit, OnDestroy {
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  public state = signal<AppState>(ngrxStore.getState());
  private unsubscribe?: () => void;

  public isEditMode = false;
  public invoiceId: string | null = null;

  // Form fields
  public invoiceNumber = '';
  public customerId = '';
  public issueDate = '';
  public dueDate = '';
  public currency = 'USD';
  public items: InvoiceItem[] = [];
  public notes = '';
  public terms = '';

  // Overall invoice-level discount & tax
  public overallDiscountType: 'percentage' | 'fixed' = 'percentage';
  public overallDiscountValue = 0;
  public overallTaxRate = 0;

  // Customer modal
  public showCustomerModal = false;
  public customerToEdit: Customer | null = null;

  // Calculated totals
  public subtotal = 0;
  public lineItemTaxTotal = 0;
  public lineItemDiscountTotal = 0;
  public overallDiscountAmount = 0;
  public overallTaxAmount = 0;
  public taxTotal = 0;
  public discountTotal = 0;
  public grandTotal = 0;

  ngOnInit(): void {
    this.unsubscribe = ngrxStore.subscribe((newState) => {
      this.state.set(newState);
      if (this.items.length > 0) {
        this.recalculateTotals();
      }
    });

    // Check if editing
    this.route.params.subscribe((params) => {
      const id = params['id'];
      if (id) {
        this.isEditMode = true;
        this.invoiceId = id;
        this.loadInvoice(id);
      } else {
        this.initNewInvoice();
      }
    });
  }

  ngOnDestroy(): void {
    if (this.unsubscribe) {
      this.unsubscribe();
    }
  }

  public isLight(): boolean {
    return this.state().theme === 'light';
  }

  public taxSettings(): TaxDiscountSettings {
    return this.state().taxDiscountSettings;
  }

  public activeTaxRates(): TaxRate[] {
    return this.state().taxRates.filter((t) => t.isActive);
  }

  public activeDiscountRules(): DiscountRule[] {
    return this.state().discountRules.filter((d) => d.isActive);
  }

  public applyDiscountRule(ruleId: string): void {
    if (!this.taxSettings().enableOverallDiscount || !ruleId) return;
    const rule = this.activeDiscountRules().find((r) => r.id === ruleId);
    if (!rule) return;
    this.overallDiscountType = rule.type;
    this.overallDiscountValue = rule.value;
    this.recalculateTotals();
  }

  public goToTaxSettings(): void {
    this.router.navigate(['/settings/tax']);
  }

  public get selectedCustomer(): Customer | null {
    return this.state().customers.find((c) => c.id === this.customerId) || null;
  }

  public set selectedCustomer(customer: Customer | null) {
    // Handled via getter
  }

  private getDefaultTaxRate(): number {
    const active = this.activeTaxRates();
    const defaultId = this.state().invoiceSettings.defaultTaxRateId;
    const byId = active.find((t) => t.id === defaultId);
    if (byId) return byId.rate;
    const byDefault = active.find((t) => t.isDefault);
    if (byDefault) return byDefault.rate;
    return active[0]?.rate ?? 0;
  }

  private loadInvoice(id: string): void {
    const invoice = this.state().invoices.find((i) => i.id === id);
    if (invoice) {
      this.invoiceNumber = invoice.invoiceNumber;
      this.customerId = String(invoice.customerId || '');
      this.issueDate = invoice.issueDate;
      this.dueDate = invoice.dueDate;
      this.currency = invoice.currency || 'USD';
      this.items = (invoice.items || []).map((item) => ({
        ...item,
        taxRate: item.taxRate ?? 0,
        discountPercent: item.discountPercent ?? 0,
      }));
      this.notes = invoice.notes || '';
      this.terms = invoice.terms || '';

      const hasLineDiscounts = this.items.some(
        (i) => (i.discountPercent || 0) > 0,
      );
      if (invoice.overallDiscountValue !== undefined) {
        this.overallDiscountType = invoice.overallDiscountType || 'percentage';
        this.overallDiscountValue = invoice.overallDiscountValue;
      } else if (!hasLineDiscounts && (invoice.discountTotal || 0) > 0) {
        this.overallDiscountType = 'fixed';
        this.overallDiscountValue = invoice.discountTotal;
      } else {
        this.overallDiscountType = 'percentage';
        this.overallDiscountValue = 0;
      }

      this.overallTaxRate = invoice.overallTaxRate ?? 0;
      this.recalculateTotals();
    }
  }

  private initNewInvoice(): void {
    const settings = this.state().invoiceSettings;
    const defaultTax = this.getDefaultTaxRate();
    this.invoiceNumber = `${settings.invoicePrefix || 'INV-'}${Date.now().toString().slice(-6)}`;
    this.issueDate = new Date().toISOString().slice(0, 10);
    const due = new Date();
    due.setDate(due.getDate() + 30);
    this.dueDate = due.toISOString().slice(0, 10);
    this.currency = settings.defaultCurrency || 'USD';
    this.overallDiscountType = 'percentage';
    this.overallDiscountValue = 0;
    this.overallTaxRate = 0;
    this.items = [
      {
        id: `itm-${Date.now()}`,
        description: 'Software Architecture & Development Services',
        quantity: 1,
        unitPrice: 1500.0,
        taxRate: defaultTax,
        discountPercent: 0,
        amount: 1500.0,
      },
    ];
    this.notes = settings.footerNotes || '';
    this.terms = 'Payment due within 30 days of invoice date.';
    this.recalculateTotals();
  }

  public onCustomerChange(customerId: string): void {
    this.customerId = customerId;
  }

  public recalculateTotals(): void {
    const settings = this.taxSettings();
    let subtotal = 0;
    let lineDiscountTotal = 0;
    let lineTaxTotal = 0;

    this.items.forEach((item) => {
      const qty = Math.max(0, Number(item.quantity) || 0);
      const price = Math.max(0, Number(item.unitPrice) || 0);
      const lineBase = qty * price;

      const itemDiscountPct = settings.enableLineItemDiscount
        ? Math.min(100, Math.max(0, Number(item.discountPercent) || 0))
        : 0;
      const lineDiscount = lineBase * (itemDiscountPct / 100);
      const lineNetAfterDiscount = lineBase - lineDiscount;

      const itemTaxPct = settings.enableLineItemTax
        ? Math.max(0, Number(item.taxRate) || 0)
        : 0;
      const lineTax = lineNetAfterDiscount * (itemTaxPct / 100);
      const lineTotal = lineNetAfterDiscount + lineTax;

      subtotal += lineBase;
      lineDiscountTotal += lineDiscount;
      lineTaxTotal += lineTax;
      item.taxAmount = lineTax;
      item.amount = lineTotal;
    });

    const netAfterLineDiscounts = Math.max(0, subtotal - lineDiscountTotal);

    let overallDiscountAmount = 0;
    if (settings.enableOverallDiscount) {
      const rawDiscount = Math.max(0, Number(this.overallDiscountValue) || 0);
      if (this.overallDiscountType === 'percentage') {
        const pct = Math.min(100, rawDiscount);
        overallDiscountAmount = netAfterLineDiscounts * (pct / 100);
      } else {
        overallDiscountAmount = Math.min(netAfterLineDiscounts, rawDiscount);
      }
    }

    const taxableAfterAllDiscounts = Math.max(
      0,
      netAfterLineDiscounts - overallDiscountAmount,
    );

    const overallTaxAmount = settings.enableOverallTax
      ? taxableAfterAllDiscounts *
        (Math.max(0, Number(this.overallTaxRate) || 0) / 100)
      : 0;

    this.subtotal = subtotal;
    this.lineItemDiscountTotal = lineDiscountTotal;
    this.lineItemTaxTotal = lineTaxTotal;
    this.overallDiscountAmount = overallDiscountAmount;
    this.overallTaxAmount = overallTaxAmount;
    this.discountTotal = lineDiscountTotal + overallDiscountAmount;
    this.taxTotal = lineTaxTotal + overallTaxAmount;
    this.grandTotal = Math.max(
      0,
      subtotal - this.discountTotal + this.taxTotal,
    );
  }

  public addItem(): void {
    this.items.push({
      id: `itm-${Date.now()}`,
      description: '',
      quantity: 1,
      unitPrice: 100.0,
      taxRate: this.getDefaultTaxRate(),
      discountPercent: 0,
      amount: 100.0,
    });
    this.recalculateTotals();
  }

  public removeItem(id: string): void {
    if (this.items.length === 1) return;
    this.items = this.items.filter((item) => item.id !== id);
    this.recalculateTotals();
  }

  public loadMultiPagePreset(): void {
    this.items = [
      {
        id: 'm-1',
        description:
          'Phase 1: Cloud Infrastructure Setup & Multi-AZ VPC Configuration',
        quantity: 1,
        unitPrice: 12500,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 12500,
      },
      {
        id: 'm-2',
        description:
          'Phase 1.1: Production Kubernetes Cluster & Ingress Controller Configuration',
        quantity: 2,
        unitPrice: 4500,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 9000,
      },
      {
        id: 'm-3',
        description:
          'Phase 1.2: Multi-Region PostgreSQL High-Availability Database Cluster',
        quantity: 1,
        unitPrice: 8000,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 8000,
      },
      {
        id: 'm-4',
        description:
          'Phase 2: ASP.NET Core Web API Microservices Architecture Development',
        quantity: 120,
        unitPrice: 150,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 18000,
      },
      {
        id: 'm-5',
        description:
          'Phase 2.1: IdentityProvider & OAuth 2.0 / OpenID Connect Single Sign-On Integration',
        quantity: 40,
        unitPrice: 175,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 7000,
      },
      {
        id: 'm-6',
        description:
          'Phase 2.2: Event-Driven Kafka Messaging Queue Integration for Billing Workflows',
        quantity: 60,
        unitPrice: 160,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 9600,
      },
      {
        id: 'm-7',
        description:
          'Phase 3: Angular Enterprise Clean Architecture Frontend Application Development',
        quantity: 160,
        unitPrice: 140,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 22400,
      },
      {
        id: 'm-8',
        description:
          'Phase 3.1: NgRx Reactive State Management & Signal Store Implementation',
        quantity: 50,
        unitPrice: 150,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 7500,
      },
      {
        id: 'm-9',
        description:
          'Phase 3.2: Custom A4 Print Engine & PDF Template Pagination Engine Configuration',
        quantity: 30,
        unitPrice: 180,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 5400,
      },
      {
        id: 'm-10',
        description:
          'Phase 4: Stripe & Bank Wire Gateway Payment Portal System Integration',
        quantity: 1,
        unitPrice: 6500,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 6500,
      },
      {
        id: 'm-11',
        description:
          'Phase 4.1: Automated Recurring Invoicing & Subscription Engine Setup',
        quantity: 1,
        unitPrice: 4800,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 4800,
      },
      {
        id: 'm-12',
        description:
          'Phase 5: Enterprise Security Hardening, Penetration Testing & SOC-2 Audit Prep',
        quantity: 1,
        unitPrice: 11000,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 11000,
      },
      {
        id: 'm-13',
        description:
          'Phase 5.1: Automated Compliance Logging & Audit Trail System Implementation',
        quantity: 40,
        unitPrice: 150,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 6000,
      },
      {
        id: 'm-14',
        description:
          'Phase 6: Comprehensive Quality Assurance & Automated Cypress E2E Testing Suite',
        quantity: 80,
        unitPrice: 120,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 9600,
      },
      {
        id: 'm-15',
        description:
          'Phase 6.1: Load & Stress Performance Benchmark Testing under 10k Concurrent Users',
        quantity: 25,
        unitPrice: 160,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 4000,
      },
      {
        id: 'm-16',
        description:
          'Phase 7: CI/CD Pipeline Automation (GitHub Actions to Kubernetes Cloud Run)',
        quantity: 1,
        unitPrice: 3500,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 3500,
      },
      {
        id: 'm-17',
        description:
          'Phase 7.1: Disaster Recovery Plan, Automated Nightly Snapshots & Backup Drills',
        quantity: 1,
        unitPrice: 2800,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 2800,
      },
      {
        id: 'm-18',
        description:
          'Phase 8: Enterprise Team Training, Onboarding Workshops & Knowledge Transfer (40 Hrs)',
        quantity: 40,
        unitPrice: 130,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 5200,
      },
      {
        id: 'm-19',
        description:
          'Annual Premium 24/7 SLA Support & Guaranteed 15-Minute Critical Incident Response',
        quantity: 1,
        unitPrice: 18000,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 18000,
      },
      {
        id: 'm-20',
        description:
          'Dedicated Senior Principal Architect On-Call Retainer (Q3 & Q4 2026)',
        quantity: 2,
        unitPrice: 5000,
        taxRate: 8.25,
        discountPercent: 0,
        amount: 10000,
      },
    ];
    this.recalculateTotals();
  }

  public setTermsPreset(days: number): void {
    const start = new Date(this.issueDate);
    start.setDate(start.getDate() + days);
    this.dueDate = start.toISOString().slice(0, 10);
    this.terms = `Net ${days} Days - Payment due by ${start.toISOString().slice(0, 10)}.`;
  }

  public openNewCustomerModal(): void {
    this.customerToEdit = null;
    this.showCustomerModal = true;
  }

  public openEditCustomerModal(): void {
    this.customerToEdit = this.selectedCustomer;
    this.showCustomerModal = true;
  }

  public closeCustomerModal(): void {
    this.showCustomerModal = false;
    this.customerToEdit = null;
  }

  public onCustomerSaved(customer: Customer): void {
    this.customerId = customer.id;
    this.closeCustomerModal();
  }

  public saveInvoice(status: 'draft' | 'sent'): void {
    const customer = this.selectedCustomer;
    if (!customer) {
      alert('Please select a customer');
      return;
    }

    this.recalculateTotals();

    const settings = this.taxSettings();
    // Ensure all required fields are present
    const invoiceData: Invoice = {
      id:
        this.isEditMode && this.invoiceId
          ? this.invoiceId
          : `inv-${Date.now()}`,
      invoiceNumber: this.invoiceNumber,
      companyName: this.state().company?.name || 'Apex Global Solutions Inc.',
      customerId: this.customerId,
      customerName: customer.companyName || customer.name || '',
      customerEmail: customer.email || '',
      customerAddress: customer.billingAddress
        ? `${customer.billingAddress.street || ''}, ${customer.billingAddress.city || ''}, ${customer.billingAddress.state || ''} ${customer.billingAddress.postalCode || ''}`
        : '',
      customerTaxId: customer.taxId || '',
      status: status,
      issueDate: this.issueDate,
      dueDate: this.dueDate,
      currency: this.currency || 'USD',
      items: this.items.map((item) => ({
        ...item,
        taxRate: settings.enableLineItemTax ? Number(item.taxRate) || 0 : 0,
        discountPercent: settings.enableLineItemDiscount
          ? Number(item.discountPercent) || 0
          : 0,
      })),
      subtotal: this.subtotal || 0,
      taxTotal: this.taxTotal || 0,
      discountTotal: this.discountTotal || 0,
      lineItemTaxTotal: this.lineItemTaxTotal || 0,
      lineItemDiscountTotal: this.lineItemDiscountTotal || 0,
      overallDiscountType: settings.enableOverallDiscount
        ? this.overallDiscountType
        : 'percentage',
      overallDiscountValue: settings.enableOverallDiscount
        ? Number(this.overallDiscountValue) || 0
        : 0,
      overallDiscountAmount: this.overallDiscountAmount || 0,
      overallTaxRate: settings.enableOverallTax
        ? Number(this.overallTaxRate) || 0
        : 0,
      overallTaxAmount: this.overallTaxAmount || 0,
      shippingFee: 0,
      grandTotal: this.grandTotal || 0,
      amountPaid: 0,
      balanceDue: this.grandTotal || 0,
      notes: this.notes || '',
      terms: this.terms || '',
      createdById: this.state().auth.user?.id || 'usr-admin',
      createdByEmail: this.state().auth.user?.email || 'admin@apexglobal.com',
      createdAt:
        this.isEditMode && this.invoiceId
          ? this.state().invoices.find((i) => i.id === this.invoiceId)
              ?.createdAt || new Date().toISOString()
          : new Date().toISOString(),
      updatedAt: new Date().toISOString(),
    };

    if (this.isEditMode) {
      ngrxStore.dispatch({
        type: '[Invoice] Update Invoice',
        payload: invoiceData,
      });
    } else {
      ngrxStore.dispatch({
        type: '[Invoice] Add Invoice',
        payload: invoiceData,
      });
    }

    this.router.navigate(['/invoices']);
  }
  public backToInvoices(): void {
    this.router.navigate(['/invoices']);
  }
}
