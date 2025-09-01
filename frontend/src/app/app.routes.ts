
import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';

export const routes: Routes = [
  {
    path: '',
    redirectTo: '/login',
    pathMatch: 'full'
  },
  {
    path: 'login',
    loadComponent: () => import('./features/auth/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'dashboard',
    canActivate: [authGuard],
    loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent),
    data: { roles: ['SuperAdmin', 'SocietyAdmin', 'User', 'Member'] }
  },
  {
    path: 'societies',
    canActivate: [authGuard, roleGuard],
    loadComponent: () => import('./features/societies/society-list/society-list.component').then(m => m.SocietyListComponent),
    data: { roles: ['SuperAdmin'] }
  },
  {
    path: 'societies/create',
    canActivate: [authGuard, roleGuard],
    loadComponent: () => import('./features/societies/society-form/society-form.component').then(m => m.SocietyFormComponent),
    data: { roles: ['SuperAdmin'] }
  },
  {
    path: 'societies/:id/edit',
    canActivate: [authGuard, roleGuard],
    loadComponent: () => import('./features/societies/society-form/society-form.component').then(m => m.SocietyFormComponent),
    data: { roles: ['SuperAdmin', 'SocietyAdmin'] }
  },
  {
    path: 'users',
    canActivate: [authGuard, roleGuard],
    loadComponent: () => import('./features/users/user-list/user-list.component').then(m => m.UserListComponent),
    data: { roles: ['SuperAdmin', 'SocietyAdmin'] }
  },
  {
    path: 'users/create',
    canActivate: [authGuard, roleGuard],
    loadComponent: () => import('./features/users/user-form/user-form.component').then(m => m.UserFormComponent),
    data: { roles: ['SuperAdmin', 'SocietyAdmin'] }
  },
  {
    path: 'members',
    canActivate: [authGuard, roleGuard],
    loadComponent: () => import('./features/members/member-list/member-list.component').then(m => m.MemberListComponent),
    data: { roles: ['SuperAdmin', 'SocietyAdmin'] }
  },
  {
    path: 'members/create',
    canActivate: [authGuard, roleGuard],
    loadComponent: () => import('./features/members/member-form/member-form.component').then(m => m.MemberFormComponent),
    data: { roles: ['SuperAdmin', 'SocietyAdmin'] }
  },
  {
    path: 'loans',
    canActivate: [authGuard, roleGuard],
    loadComponent: () => import('./features/loans/loan-list/loan-list.component').then(m => m.LoanListComponent),
    data: { roles: ['SuperAdmin', 'SocietyAdmin', 'User'] }
  },
  {
    path: 'loans/create',
    canActivate: [authGuard, roleGuard],
    loadComponent: () => import('./features/loans/loan-form/loan-form.component').then(m => m.LoanFormComponent),
    data: { roles: ['SuperAdmin', 'SocietyAdmin'] }
  },
  {
    path: 'monthly-demand',
    canActivate: [authGuard, roleGuard],
    loadComponent: () => import('./features/monthly-demand/monthly-demand.component').then(m => m.MonthlyDemandComponent),
    data: { roles: ['SuperAdmin', 'SocietyAdmin'] }
  },
  {
    path: 'vouchers',
    canActivate: [authGuard, roleGuard],
    loadComponent: () => import('./features/vouchers/voucher-list/voucher-list.component').then(m => m.VoucherListComponent),
    data: { roles: ['SuperAdmin', 'SocietyAdmin'] }
  },
  {
    path: 'vouchers/create',
    canActivate: [authGuard, roleGuard],
    loadComponent: () => import('./features/vouchers/voucher-form/voucher-form.component').then(m => m.VoucherFormComponent),
    data: { roles: ['SuperAdmin', 'SocietyAdmin'] }
  },
  {
    path: 'reports/loans',
    canActivate: [authGuard, roleGuard],
    loadComponent: () => import('./features/reports/loan-report/loan-report.component').then(m => m.LoanReportComponent),
    data: { roles: ['SuperAdmin', 'SocietyAdmin', 'User'] }
  },
  {
    path: '**',
    redirectTo: '/login'
  }
];
