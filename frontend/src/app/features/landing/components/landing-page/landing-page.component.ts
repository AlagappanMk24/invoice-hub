import {
  ChangeDetectionStrategy,
  Component,
  HostListener,
  computed,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { CommonModule, DOCUMENT } from '@angular/common';
import { Router } from '@angular/router';

export interface NavLink {
  id: string;
  label: string;
}

export interface FeatureItem {
  id: string;
  title: string;
  description: string;
  metric: string;
  accent: 'indigo' | 'emerald';
}

export interface WorkflowStep {
  number: string;
  title: string;
  description: string;
  highlight: string;
}

export interface PricingPlan {
  id: string;
  name: string;
  tagline: string;
  priceLabel: string;
  periodLabel: string;
  annualNote: string;
  recommended: boolean;
  ctaLabel: string;
  features: string[];
}

export interface PreviewInvoice {
  id: string;
  number: string;
  client: string;
  status: 'Paid' | 'Pending' | 'Auto-Scheduled';
  statusTone: 'paid' | 'pending' | 'scheduled';
  currency: string;
  monthlyAmount: number;
  annualAmount: number;
  dueLabel: string;
  paymentRail: string;
  taxLabel: string;
}

export interface FooterColumn {
  heading: string;
  links: { label: string; targetId?: string; action?: 'signin' | 'trial' }[];
}

@Component({
  selector: 'app-landing-page',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './landing-page.component.html',
  styleUrls: ['./landing-page.component.css'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LandingPageComponent {
  private readonly router = inject(Router, { optional: true });
  private readonly document = inject(DOCUMENT);

  /** When true (default), Sign In and Get Started also trigger Angular Router navigation. */
  public readonly autoNavigate = input<boolean>(true);

  /** Emitted when the user activates any Sign In CTA. */
  public readonly signInRequested = output<void>();

  /** Emitted when the user activates Start Free Trial / Get Started / Plan CTA. */
  public readonly getStartedRequested = output<{
    planId?: string;
    billingCycle: 'monthly' | 'annual';
  }>();

  public readonly mobileMenuOpen = signal<boolean>(false);
  public readonly billingCycle = signal<'monthly' | 'annual'>('annual');
  public readonly activePreviewIndex = signal<number>(0);

  public readonly navLinks: NavLink[] = [
    { id: 'features', label: 'Features' },
    { id: 'how-it-works', label: 'How It Works' },
    { id: 'pricing', label: 'Pricing' },
  ];

  public readonly features: FeatureItem[] = [
    {
      id: 'automated-billing',
      title: 'Automated Recurring Billing',
      description:
        'Schedule monthly, quarterly, or milestone-based B2B invoices with automated generation, proration, and zero manual spreadsheet work.',
      metric: '99.9% on-time dispatch',
      accent: 'indigo',
    },
    {
      id: 'realtime-tracking',
      title: 'Real-Time Status Tracking',
      description:
        'Know the instant a client views, approves, or settles an invoice with live audit trails and interactive payment telemetry.',
      metric: 'Instant delivery receipts',
      accent: 'emerald',
    },
    {
      id: 'multi-currency',
      title: 'Multi-Currency & Tax Compliance',
      description:
        'Bill international accounts in USD, EUR, GBP, AUD, CAD, or INR with configurable line-item VAT, GST, and invoice-level tax rules.',
      metric: 'Line & invoice tax engine',
      accent: 'indigo',
    },
    {
      id: 'payment-reminders',
      title: 'Instant Payment Reminders',
      description:
        'Reduce Days Sales Outstanding with polite, branded reminders before and after due dates paired with one-click payment links.',
      metric: '38% faster collections',
      accent: 'emerald',
    },
  ];

  public readonly steps: WorkflowStep[] = [
    {
      number: '01',
      title: 'Configure Your Workspace',
      description:
        'Add your company branding, tax rules, currencies, and payment terms in under three minutes.',
      highlight: 'Company & tax presets ready',
    },
    {
      number: '02',
      title: 'Send Smart B2B Invoices',
      description:
        'Create single or recurring invoices with automated line-item discounts, taxes, and PDF delivery.',
      highlight: 'Branded client portal links',
    },
    {
      number: '03',
      title: 'Get Paid & Reconcile Faster',
      description:
        'Accept ACH, wire, or card settlements while InvoiceHub updates receivables and audit logs in real time.',
      highlight: 'Automated ledger reconciliation',
    },
  ];

  public readonly previewInvoices: PreviewInvoice[] = [
    {
      id: 'prev-1',
      number: 'INV-2026-2048',
      client: 'Northstar Logistics Inc.',
      status: 'Paid',
      statusTone: 'paid',
      currency: 'USD',
      monthlyAmount: 4850,
      annualAmount: 46560,
      dueLabel: 'Settled in 3 days',
      paymentRail: 'ACH Bank Transfer',
      taxLabel: '8.25% CA Sales Tax',
    },
    {
      id: 'prev-2',
      number: 'INV-2026-2049',
      client: 'Vanguard Media Group',
      status: 'Pending',
      statusTone: 'pending',
      currency: 'GBP',
      monthlyAmount: 3200,
      annualAmount: 30720,
      dueLabel: 'Viewed 12 mins ago',
      paymentRail: 'SEPA / Card Link',
      taxLabel: '20% Standard VAT',
    },
    {
      id: 'prev-3',
      number: 'INV-2026-2050',
      client: 'Horizon Health Network',
      status: 'Auto-Scheduled',
      statusTone: 'scheduled',
      currency: 'USD',
      monthlyAmount: 9400,
      annualAmount: 90240,
      dueLabel: 'Auto-sends on 1st',
      paymentRail: 'Corporate Wire',
      taxLabel: 'Line-item Tax Enabled',
    },
  ];

  public readonly activePreviewInvoice = computed<PreviewInvoice>(
    () => this.previewInvoices[this.activePreviewIndex()] ?? this.previewInvoices[0],
  );

  public readonly activePreviewAmount = computed<number>(() => {
    const invoice = this.activePreviewInvoice();
    return this.billingCycle() === 'annual'
      ? invoice.annualAmount
      : invoice.monthlyAmount;
  });

  public readonly billingSavingsText = computed<string>(() =>
    this.billingCycle() === 'annual'
      ? 'Annual billing active — 20% discount applied'
      : 'Monthly billing — switch to annual to save 20%',
  );

  public readonly pricingPlans = computed<PricingPlan[]>(() => {
    const isAnnual = this.billingCycle() === 'annual';
    return [
      {
        id: 'starter',
        name: 'Starter',
        tagline: 'For growing B2B consultancies and lean finance teams.',
        priceLabel: isAnnual ? '$24' : '$29',
        periodLabel: '/ month',
        annualNote: isAnnual ? 'Billed $288 annually' : 'Billed monthly, cancel anytime',
        recommended: false,
        ctaLabel: 'Start Starter Trial',
        features: [
          'Up to 100 invoices per month',
          'Automated payment reminders',
          'Multi-currency invoicing (6+ currencies)',
          'Branded PDF export & email delivery',
        ],
      },
      {
        id: 'growth',
        name: 'Growth',
        tagline: 'Everything scaling finance teams need to automate cash flow.',
        priceLabel: isAnnual ? '$64' : '$79',
        periodLabel: '/ month',
        annualNote: isAnnual ? 'Billed $768 annually (Save $180/yr)' : 'Billed monthly, cancel anytime',
        recommended: true,
        ctaLabel: 'Start Free Trial',
        features: [
          'Unlimited invoices & recurring schedules',
          'Line-item & overall tax/discount rules',
          'Real-time invoice view & payment telemetry',
          'Role-based access & full audit logs',
        ],
      },
      {
        id: 'enterprise',
        name: 'Enterprise',
        tagline: 'Custom controls, multi-entity billing, and dedicated support.',
        priceLabel: isAnnual ? '$159' : '$199',
        periodLabel: '/ month',
        annualNote: isAnnual ? 'Billed $1,908 annually' : 'Custom annual agreements available',
        recommended: false,
        ctaLabel: 'Get Started',
        features: [
          'Multi-company profiles & approval flows',
          'Custom ERP / webhook API integrations',
          'Dedicated account manager & 99.99% SLA',
          '2FA security & SOC 2 compliance reporting',
        ],
      },
    ];
  });

  public readonly footerColumns: FooterColumn[] = [
    {
      heading: 'Product',
      links: [
        { label: 'Features', targetId: 'features' },
        { label: 'How It Works', targetId: 'how-it-works' },
        { label: 'Pricing', targetId: 'pricing' },
      ],
    },
    {
      heading: 'Platform',
      links: [
        { label: 'Recurring Billing', targetId: 'features' },
        { label: 'Tax & Discounts', targetId: 'features' },
        { label: 'Payment Reminders', targetId: 'how-it-works' },
      ],
    },
    {
      heading: 'Account',
      links: [
        { label: 'Sign In', action: 'signin' },
        { label: 'Start Free Trial', action: 'trial' },
        { label: 'Request Demo', action: 'trial' },
      ],
    },
  ];

  public readonly currentYear = new Date().getFullYear();

  @HostListener('document:keydown.escape')
  public onEscapeKey(): void {
    if (this.mobileMenuOpen()) {
      this.mobileMenuOpen.set(false);
    }
  }

  public toggleMobileMenu(): void {
    this.mobileMenuOpen.update((open) => !open);
  }

  public closeMobileMenu(): void {
    this.mobileMenuOpen.set(false);
  }

  public setBillingCycle(cycle: 'monthly' | 'annual'): void {
    this.billingCycle.set(cycle);
  }

  public toggleBillingCycle(): void {
    this.billingCycle.update((current) =>
      current === 'annual' ? 'monthly' : 'annual',
    );
  }

  public selectPreviewInvoice(index: number): void {
    if (index >= 0 && index < this.previewInvoices.length) {
      this.activePreviewIndex.set(index);
    }
  }

  public scrollToSection(sectionId: string, event?: Event): void {
    if (event) {
      event.preventDefault();
    }
    this.closeMobileMenu();
    const target = this.document.getElementById(sectionId);
    if (!target) return;

    const prefersReducedMotion =
      typeof window !== 'undefined' &&
      window.matchMedia?.('(prefers-reduced-motion: reduce)').matches;

    target.scrollIntoView({
      behavior: prefersReducedMotion ? 'auto' : 'smooth',
      block: 'start',
    });
  }

  public onSignIn(): void {
    this.closeMobileMenu();
    this.signInRequested.emit();
    if (this.autoNavigate() && this.router) {
      this.router.navigate(['/login']);
    }
  }

  public onGetStarted(planId?: string): void {
    this.closeMobileMenu();
    this.getStartedRequested.emit({
      planId,
      billingCycle: this.billingCycle(),
    });
    if (this.autoNavigate() && this.router) {
      this.router.navigate(['/register']);
    }
  }
}
