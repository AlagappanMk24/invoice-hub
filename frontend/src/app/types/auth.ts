// export type UserRole = 'SuperAdmin' | 'Admin' | 'Customer' | 'User';

// export interface UserPermissions {
//   canManageInvoices: boolean;
//   canCreateInvoice: boolean;
//   canManageCustomers: boolean;
//   canManageCompanies: boolean;
//   canManageSettings: boolean;
//   canViewReports: boolean;
//   canProcessPayments: boolean;
//   canManageTaxes: boolean;
//   canViewAuditLogs: boolean;
// }

// export interface UserProfile {
//   id: string;
//   email: string;
//   fullName: string;
//   role: UserRole;
//   avatarUrl?: string;
//   companyId?: string;
//   isTwoFactorEnabled: boolean;
//   isTwoFactorVerified: boolean;
//   department?: string;
//   phone?: string;
// }

// export interface AuthState {
//   isAuthenticated: boolean;
//   requiresTwoFactor: boolean;
//   tempEmail?: string;
//   tempPassword?: string;
//   user: UserProfile | null;
//   token: string | null;
//   otpCountdown: number;
// }

// types/auth.ts
export type UserRole = 'SuperAdmin' | 'Admin' | 'Customer' | 'User';

export interface UserPermissions {
  canManageInvoices: boolean;
  canCreateInvoice: boolean;
  canManageCustomers: boolean;
  canManageCompanies: boolean;
  canManageSettings: boolean;
  canViewReports: boolean;
  canProcessPayments: boolean;
  canManageTaxes: boolean;
  canViewAuditLogs: boolean;
}

export interface UserProfile {
  id: string;
  email: string;
  fullName: string;
  role: UserRole;
  avatarUrl?: string;
  companyId?: string;
  isTwoFactorEnabled: boolean;
  isTwoFactorVerified: boolean;
  department?: string;
  phone?: string;
}

export interface AuthState {
  isAuthenticated: boolean;
  user: UserProfile | null;
  token: string | null;
}
