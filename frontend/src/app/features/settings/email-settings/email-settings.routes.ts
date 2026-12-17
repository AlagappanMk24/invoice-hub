import { Routes } from '@angular/router';
import { EmailSettingsComponent } from './components/email-settings/email-settings.component';

export const EMAIL_SETTINGS_ROUTES: Routes = [
  { path: '', component: EmailSettingsComponent, data: { title: 'Email Settings', breadcrumb: 'Email Settings' } },
];
