import {
  Component,
  OnInit,
  OnDestroy,
  signal,
  AfterViewInit,
  inject,
  ElementRef,
  ViewChild,
  HostListener,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  LucideChartColumn,
  LucideChartPie,
  LucideChartLine,
  LucideArrowUpRight,
  LucideUsers,
  LucideRepeat,
  LucideCreditCard,
  LucideEye,
  LucideRadio,
} from '@lucide/angular';
import { NgxEchartsDirective, provideEchartsCore } from 'ngx-echarts';
import * as echarts from 'echarts/core';
import { BarChart, LineChart, PieChart } from 'echarts/charts';
import {
  TitleComponent,
  TooltipComponent,
  GridComponent,
  LegendComponent,
} from 'echarts/components';
import { CanvasRenderer } from 'echarts/renderers';
import { Router } from '@angular/router';
import { AppState, ngrxStore } from '../../../../state/ngrx-store';
import { Invoice } from '../../../invoices/interfaces/invoice.interface';

echarts.use([
  BarChart,
  LineChart,
  PieChart,
  TitleComponent,
  TooltipComponent,
  GridComponent,
  LegendComponent,
  CanvasRenderer,
]);

@Component({
  selector: 'app-financial-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    NgxEchartsDirective,
    LucideChartColumn,
    LucideChartPie,
    LucideChartLine,
    LucideArrowUpRight,
    LucideUsers,
    LucideRepeat,
    LucideCreditCard,
    LucideEye,
    LucideRadio,
  ],
  providers: [provideEchartsCore({ echarts })],
  templateUrl: './financial-dashboard.component.html',
  styleUrls: ['./financial-dashboard.component.css'],
})
export class FinancialDashboardComponent
  implements OnInit, OnDestroy, AfterViewInit
{
  private router = inject(Router);
  @ViewChild('dashboardRoot') dashboardRoot?: ElementRef<HTMLElement>;

  public state = signal<AppState>(ngrxStore.getState());
  public chartMode = signal<'bar' | 'line'>('bar');
  private unsubscribe?: () => void;
  private chartInstance: echarts.ECharts | null = null;
  private pieChartInstance: echarts.ECharts | null = null;
  private resizeObserver?: ResizeObserver;
  public chartOptions: any = {};
  public pieChartOptions: any = {};

  private statusColors = {
    paid: '#10B981',
    sent: '#3B82F6',
    overdue: '#EF4444',
    partially_paid: '#F59E0B',
  };

  private statusColorMap: Record<string, string> = {
    Paid: '#10B981',
    'Sent / Viewed': '#3B82F6',
    Overdue: '#EF4444',
    Partial: '#F59E0B',
  };

  ngOnInit(): void {
    this.unsubscribe = ngrxStore.subscribe((newState) => {
      this.state.set(newState);
      this.updateChartOptions();
      this.updatePieChartOptions();
    });
    this.updateChartOptions();
    this.updatePieChartOptions();
  }

  ngAfterViewInit(): void {
    setTimeout(() => {
      this.updateChartOptions();
      this.updatePieChartOptions();
    }, 100);

    if (
      typeof ResizeObserver !== 'undefined' &&
      this.dashboardRoot?.nativeElement
    ) {
      this.resizeObserver = new ResizeObserver(() => {
        this.resizeCharts();
      });
      this.resizeObserver.observe(this.dashboardRoot.nativeElement);
    }
  }

  ngOnDestroy(): void {
    if (this.unsubscribe) {
      this.unsubscribe();
    }
    if (this.resizeObserver) {
      this.resizeObserver.disconnect();
    }
    if (this.chartInstance) {
      this.chartInstance.dispose();
    }
    if (this.pieChartInstance) {
      this.pieChartInstance.dispose();
    }
  }

  @HostListener('window:resize')
  public onWindowResize(): void {
    this.resizeCharts();
  }

  private resizeCharts(): void {
    this.chartInstance?.resize();
    this.pieChartInstance?.resize();
  }

  public isLight(): boolean {
    return this.state().theme === 'light';
  }

  public setChartMode(mode: 'bar' | 'line'): void {
    if (this.chartMode() !== mode) {
      this.chartMode.set(mode);
      this.updateChartOptions();
    }
  }

  public onChartInit(event: echarts.ECharts): void {
    this.chartInstance = event;
    setTimeout(() => {
      this.updateChartOptions();
      this.chartInstance?.resize();
    }, 50);
  }

  public onPieChartInit(event: echarts.ECharts): void {
    this.pieChartInstance = event;
    setTimeout(() => {
      this.updatePieChartOptions();
      this.pieChartInstance?.resize();
    }, 50);
  }

  private updateChartOptions(): void {
    const newOptions = this.getMonthlyChartOptions();
    this.chartOptions = { ...newOptions };
    if (this.chartInstance) {
      this.chartInstance.setOption(this.chartOptions, true);
    }
  }

  private updatePieChartOptions(): void {
    const newOptions = this.getPieChartOptions();
    this.pieChartOptions = { ...newOptions };
    if (this.pieChartInstance) {
      this.pieChartInstance.setOption(this.pieChartOptions, true);
    }
  }

  // Metric Calculations
  public getTotalInvoiced(): number {
    return this.state().invoices.reduce(
      (acc, i) => acc + (i.grandTotal || 0),
      0,
    );
  }

  public getTotalCollected(): number {
    return this.state().invoices.reduce(
      (acc, i) => acc + (i.amountPaid || 0),
      0,
    );
  }

  public getTotalOutstanding(): number {
    return this.state().invoices.reduce(
      (acc, i) => acc + (i.balanceDue || 0),
      0,
    );
  }

  public getOverdueAmount(): number {
    return this.state()
      .invoices.filter((i) => i.status === 'overdue')
      .reduce((acc, i) => acc + (i.balanceDue || 0), 0);
  }

  public getOverdueCount(): number {
    return this.state().invoices.filter((i) => i.status === 'overdue').length;
  }

  public getCollectionRate(): number {
    const total = this.getTotalInvoiced();
    return total > 0 ? (this.getTotalCollected() / total) * 100 : 0;
  }

  public getOutstandingShare(): number {
    const total = this.getTotalInvoiced();
    return total > 0 ? (this.getTotalOutstanding() / total) * 100 : 0;
  }

  public getAverageInvoiceValue(): number {
    const count = this.state().invoices.length;
    return count > 0 ? this.getTotalInvoiced() / count : 0;
  }

  public getActiveRecurringCount(): number {
    return this.state().recurringSchedules.filter((r) => r.status === 'active')
      .length;
  }

  public getMonthlyRecurringTotal(): number {
    return this.state()
      .recurringSchedules.filter((r) => r.status === 'active')
      .reduce((acc, r) => acc + (r.amountPerPeriod || 0), 0);
  }

  public getPieChartOptions(): any {
    const isLight = this.isLight();
    const data = this.getStatusChartData();
    const total = this.state().invoices.length;

    return {
      tooltip: {
        trigger: 'item',
        backgroundColor: isLight ? '#FFFFFF' : '#0F172A',
        borderColor: isLight ? '#E2E8F0' : '#334155',
        borderWidth: 1,
        borderRadius: 10,
        padding: [10, 14],
        textStyle: {
          color: isLight ? '#0F172A' : '#FFFFFF',
          fontSize: 12,
          fontWeight: 500,
        },
        formatter: (params: any) => {
          const percent = params.percent;
          const value = params.value;
          const name = params.name;
          const color = this.statusColorMap[name] || '#64748B';

          return `<div style="font-weight: 600; font-size: 13px; margin-bottom: 6px; color: ${isLight ? '#0F172A' : '#F1F5F9'}">
            <span style="display: inline-block; width: 9px; height: 9px; border-radius: 50%; background: ${color}; margin-right: 7px;"></span>
            ${name}
          </div>
          <div style="display: flex; justify-content: space-between; gap: 16px; color: ${isLight ? '#475569' : '#94A3B8'}">
            <span>Invoices:</span>
            <strong style="color: ${isLight ? '#0F172A' : '#F1F5F9'}">${value}</strong>
          </div>
          <div style="display: flex; justify-content: space-between; gap: 16px; color: ${isLight ? '#475569' : '#94A3B8'}">
            <span>Share:</span>
            <strong style="color: ${isLight ? '#0F172A' : '#F1F5F9'}">${percent}%</strong>
          </div>`;
        },
      },
      title: {
        text: `${total}`,
        subtext: 'Invoices',
        left: 'center',
        top: '39%',
        itemGap: 2,
        textStyle: {
          fontSize: 22,
          fontWeight: 800,
          color: isLight ? '#0F172A' : '#F8FAFC',
        },
        subtextStyle: {
          fontSize: 11,
          fontWeight: 500,
          color: isLight ? '#64748B' : '#94A3B8',
        },
      },
      series: [
        {
          type: 'pie',
          radius: ['56%', '80%'],
          center: ['50%', '50%'],
          avoidLabelOverlap: true,
          padAngle: 3,
          itemStyle: {
            borderRadius: 6,
            borderColor: isLight ? '#FFFFFF' : '#0F172A',
            borderWidth: 2,
          },
          label: { show: false },
          emphasis: {
            scale: true,
            scaleSize: 6,
          },
          data: data.map((item) => ({
            name: item.name,
            value: item.value,
            itemStyle: { color: item.color },
          })),
          animationDuration: 800,
          animationEasing: 'cubicOut',
        },
      ],
    };
  }

  public getMonthlyChartOptions(): any {
    const isLight = this.isLight();
    const data = this.getMonthlyChartData();
    const isLine = this.chartMode() === 'line';

    const invoicedGradient = new echarts.graphic.LinearGradient(0, 0, 0, 1, [
      { offset: 0, color: '#3B82F6' },
      { offset: 1, color: '#6366F1' },
    ]);
    const collectedGradient = new echarts.graphic.LinearGradient(0, 0, 0, 1, [
      { offset: 0, color: '#10B981' },
      { offset: 1, color: '#14B8A6' },
    ]);

    return {
      tooltip: {
        trigger: 'axis',
        backgroundColor: isLight ? '#FFFFFF' : '#0F172A',
        borderColor: isLight ? '#E2E8F0' : '#334155',
        borderWidth: 1,
        borderRadius: 10,
        padding: [10, 14],
        textStyle: {
          color: isLight ? '#0F172A' : '#FFFFFF',
          fontSize: 12,
          fontWeight: 500,
        },
        formatter: (params: any[]) => {
          if (!params || params.length === 0) return '';
          const month = params[0].axisValue;
          let html = `<div style="font-weight: 700; font-size: 13px; margin-bottom: 6px; color: ${isLight ? '#0F172A' : '#F1F5F9'}">${month} 2026</div>`;

          params.forEach((p: any) => {
            const value = Number(p.value || 0);
            const label = p.seriesName;
            const seriesColor =
              label === 'Revenue Collected' ? '#10B981' : '#3B82F6';

            html += `<div style="display: flex; justify-content: space-between; align-items: center; padding: 3px 0; gap: 18px;">
              <span style="display: flex; align-items: center; gap: 7px;">
                <span style="display: inline-block; width: 9px; height: 9px; border-radius: 3px; background: ${seriesColor};"></span>
                <span style="color: ${isLight ? '#475569' : '#CBD5E1'}">${label}</span>
              </span>
              <strong style="color: ${seriesColor}">$${value.toLocaleString()}</strong>
            </div>`;
          });

          return html;
        },
      },
      legend: {
        data: ['Total Invoiced', 'Revenue Collected'],
        bottom: 0,
        textStyle: {
          color: isLight ? '#475569' : '#94A3B8',
          fontSize: 12,
          fontWeight: 500,
        },
        itemWidth: 12,
        itemHeight: 12,
      },
      grid: {
        top: 16,
        right: 12,
        left: 8,
        bottom: 36,
        containLabel: true,
      },
      xAxis: {
        type: 'category',
        boundaryGap: !isLine,
        data: data.map((d) => d.month),
        axisLine: {
          lineStyle: {
            color: isLight ? '#E2E8F0' : '#334155',
            width: 1,
          },
        },
        axisLabel: {
          color: isLight ? '#64748B' : '#94A3B8',
          fontSize: 11,
          fontWeight: 500,
        },
        axisTick: { show: false },
      },
      yAxis: {
        type: 'value',
        splitLine: {
          lineStyle: {
            color: isLight ? '#F1F5F9' : '#1E293B',
            type: 'dashed',
          },
        },
        axisLabel: {
          color: isLight ? '#64748B' : '#94A3B8',
          fontSize: 11,
          formatter: (value: number) => {
            if (value >= 1000) {
              return '$' + (value / 1000).toFixed(0) + 'k';
            }
            return '$' + value;
          },
        },
        axisLine: { show: false },
        axisTick: { show: false },
      },
      series: isLine
        ? [
            {
              name: 'Total Invoiced',
              type: 'line',
              smooth: true,
              symbol: 'circle',
              symbolSize: 7,
              data: data.map((d) => d.invoiced),
              lineStyle: { width: 3, color: '#3B82F6' },
              itemStyle: { color: '#3B82F6' },
              areaStyle: {
                color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
                  { offset: 0, color: 'rgba(59, 130, 246, 0.28)' },
                  { offset: 1, color: 'rgba(59, 130, 246, 0.02)' },
                ]),
              },
            },
            {
              name: 'Revenue Collected',
              type: 'line',
              smooth: true,
              symbol: 'circle',
              symbolSize: 7,
              data: data.map((d) => d.collected),
              lineStyle: { width: 3, color: '#10B981' },
              itemStyle: { color: '#10B981' },
              areaStyle: {
                color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [
                  { offset: 0, color: 'rgba(16, 185, 129, 0.28)' },
                  { offset: 1, color: 'rgba(16, 185, 129, 0.02)' },
                ]),
              },
            },
          ]
        : [
            {
              name: 'Total Invoiced',
              type: 'bar',
              data: data.map((d) => d.invoiced),
              itemStyle: {
                color: invoicedGradient,
                borderRadius: [6, 6, 0, 0],
              },
              barGap: '18%',
              barMaxWidth: 22,
              emphasis: {
                itemStyle: {
                  shadowBlur: 12,
                  shadowColor: 'rgba(59, 130, 246, 0.35)',
                },
              },
            },
            {
              name: 'Revenue Collected',
              type: 'bar',
              data: data.map((d) => d.collected),
              itemStyle: {
                color: collectedGradient,
                borderRadius: [6, 6, 0, 0],
              },
              barMaxWidth: 22,
              emphasis: {
                itemStyle: {
                  shadowBlur: 12,
                  shadowColor: 'rgba(16, 185, 129, 0.35)',
                },
              },
            },
          ],
    };
  }

  public getMonthlyChartData(): {
    month: string;
    invoiced: number;
    collected: number;
  }[] {
    const months = [
      'Jan',
      'Feb',
      'Mar',
      'Apr',
      'May',
      'Jun',
      'Jul',
      'Aug',
      'Sep',
      'Oct',
      'Nov',
      'Dec',
    ];
    const map = new Map<string, { invoiced: number; collected: number }>();
    months.forEach((m) => map.set(m, { invoiced: 0, collected: 0 }));

    this.state().invoices.forEach((inv) => {
      const date = new Date(inv.issueDate || inv.dueDate || Date.now());
      const monthName = months[date.getMonth()];
      if (monthName && map.has(monthName)) {
        const current = map.get(monthName)!;
        current.invoiced += inv.grandTotal || 0;
        current.collected += inv.amountPaid || 0;
      }
    });

    return months.map((m) => ({
      month: m,
      invoiced: map.get(m)?.invoiced || 0,
      collected: map.get(m)?.collected || 0,
    }));
  }

  public getStatusChartData(): {
    name: string;
    value: number;
    amount: number;
    color: string;
    percent: number;
  }[] {
    const invoices = this.state().invoices;
    const total = invoices.length;
    const groups = [
      {
        name: 'Paid',
        items: invoices.filter((i) => i.status === 'paid'),
        color: this.statusColors.paid,
      },
      {
        name: 'Sent / Viewed',
        items: invoices.filter(
          (i) => i.status === 'sent' || i.status === 'viewed',
        ),
        color: this.statusColors.sent,
      },
      {
        name: 'Partial',
        items: invoices.filter((i) => i.status === 'partially_paid'),
        color: this.statusColors.partially_paid,
      },
      {
        name: 'Overdue',
        items: invoices.filter((i) => i.status === 'overdue'),
        color: this.statusColors.overdue,
      },
    ];

    return groups.map((g) => ({
      name: g.name,
      value: g.items.length,
      amount: g.items.reduce((sum, i) => sum + (i.grandTotal || 0), 0),
      color: g.color,
      percent: total > 0 ? Math.round((g.items.length / total) * 100) : 0,
    }));
  }

  public getTopInvoices(): Invoice[] {
    return [...this.state().invoices]
      .sort((a, b) => (b.grandTotal || 0) - (a.grandTotal || 0))
      .slice(0, 5);
  }

  public getInitials(name: string): string {
    const parts = (name || 'C').trim().split(/\s+/);
    if (parts.length >= 2) {
      return (parts[0][0] + parts[1][0]).toUpperCase();
    }
    return parts[0].slice(0, 2).toUpperCase();
  }

  public getStatusClass(status: string): string {
    const base =
      'inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full text-[10px] font-bold uppercase tracking-wider border ';
    switch (status) {
      case 'paid':
        return (
          base +
          (this.isLight()
            ? 'bg-emerald-50 text-emerald-700 border-emerald-200'
            : 'bg-emerald-500/15 text-emerald-300 border-emerald-500/30')
        );
      case 'overdue':
        return (
          base +
          (this.isLight()
            ? 'bg-rose-50 text-rose-700 border-rose-200'
            : 'bg-rose-500/15 text-rose-300 border-rose-500/30')
        );
      case 'partially_paid':
        return (
          base +
          (this.isLight()
            ? 'bg-amber-50 text-amber-700 border-amber-200'
            : 'bg-amber-500/15 text-amber-300 border-amber-500/30')
        );
      default:
        return (
          base +
          (this.isLight()
            ? 'bg-blue-50 text-blue-700 border-blue-200'
            : 'bg-blue-500/15 text-blue-300 border-blue-500/30')
        );
    }
  }

  public getStatusDotClass(status: string): string {
    switch (status) {
      case 'paid':
        return 'bg-emerald-500';
      case 'overdue':
        return 'bg-rose-500';
      case 'partially_paid':
        return 'bg-amber-500';
      default:
        return 'bg-blue-500';
    }
  }

  public getEventDotClass(type: string): string {
    switch (type) {
      case 'success':
        return 'bg-emerald-500 ring-emerald-500/20';
      case 'warning':
        return 'bg-amber-500 ring-amber-500/20';
      case 'error':
        return 'bg-rose-500 ring-rose-500/20';
      default:
        return 'bg-blue-500 ring-blue-500/20';
    }
  }

  public getEventTitleClass(type: string): string {
    switch (type) {
      case 'success':
        return this.isLight() ? 'text-emerald-700' : 'text-emerald-400';
      case 'warning':
        return this.isLight() ? 'text-amber-700' : 'text-amber-400';
      case 'error':
        return this.isLight() ? 'text-rose-700' : 'text-rose-400';
      default:
        return this.isLight() ? 'text-blue-700' : 'text-blue-400';
    }
  }

  // Navigation Actions
  public createInvoice(): void {
    this.router.navigate(['/invoices/create']);
  }

  public importInvoices(): void {
    this.router.navigate(['/invoices/list']);
  }

  public viewAllInvoices(): void {
    this.router.navigate(['/invoices/list']);
  }

  public viewInvoice(invoiceId: string | number): void {
    this.router.navigate(['/invoices/view', invoiceId]);
  }

  public goToRecurring(): void {
    this.router.navigate(['/recurring']);
  }

  public goToCustomers(): void {
    this.router.navigate(['/customers']);
  }

  public goToPayments(): void {
    this.router.navigate(['/payments']);
  }

  public exportCSV(): void {
    const invoices = this.state().invoices;
    if (!invoices || invoices.length === 0) {
      return;
    }

    const headers = [
      'Invoice Number',
      'Customer',
      'Email',
      'Issue Date',
      'Due Date',
      'Subtotal',
      'Tax',
      'Total',
      'Paid',
      'Balance',
      'Status',
    ];

    const escapeCsv = (val: unknown): string => {
      const str = String(val ?? '');
      return `"${str.replace(/"/g, '""')}"`;
    };

    const rows = invoices.map((inv) =>
      [
        inv.invoiceNumber,
        inv.customerName,
        inv.customerEmail || '',
        new Date(inv.issueDate).toLocaleDateString(),
        new Date(inv.dueDate).toLocaleDateString(),
        (inv.subtotal || 0).toFixed(2),
        (inv.taxTotal || 0).toFixed(2),
        (inv.grandTotal || 0).toFixed(2),
        (inv.amountPaid || 0).toFixed(2),
        (inv.balanceDue || 0).toFixed(2),
        inv.status,
      ]
        .map(escapeCsv)
        .join(','),
    );

    const csvContent = [headers.map(escapeCsv).join(','), ...rows].join('\n');
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const url = window.URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = `invoices_export_${new Date().toISOString().split('T')[0]}.csv`;
    link.click();
    window.URL.revokeObjectURL(url);
  }
}
