import { Routes } from '@angular/router';
import { AuditLogComponent } from './components/audit-log/audit-log.component';

export const AUDIT_LOG_ROUTES: Routes = [
  { path: '', component: AuditLogComponent, data: { title: 'Audit Logs', breadcrumb: 'Audit Logs' } },
];
