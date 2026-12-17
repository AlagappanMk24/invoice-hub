import { Routes } from '@angular/router';
import { CompanyManagerComponent } from './components/company-manager/company-manager.component';

export const COMPANY_PROFILE_ROUTES: Routes = [
  { path: '', component: CompanyManagerComponent, data: { title: 'Company Profiles', breadcrumb: 'Company Profiles' } },
];
