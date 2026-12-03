import { authGuard, permissionGuard } from '@abp/ng.core';
import { Routes } from '@angular/router';

export const appRoutes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    canActivate: [authGuard],
    loadChildren: () => import('./home/home.routes').then(m => m.homeRoutes),
  },
  {
    path: 'account',
    loadChildren: () => import('@abp/ng.account').then(m => m.createRoutes()),
  },
  {
    path: 'identity',
    loadChildren: () => import('@abp/ng.identity').then(m => m.createRoutes()),
  },
  {
    path: 'tenant-management',
    loadChildren: () =>
      import('@abp/ng.tenant-management').then(m => m.createRoutes()),
  },
  {
    path: 'setting-management',
    loadChildren: () =>
      import('@abp/ng.setting-management').then(m => m.createRoutes()),
  },
  {
    path: 'fleet',
    loadChildren: () => import('@trans-flow/fleet').then(m => m.fleetRoutes),
  },
  {
    path: 'operator',
    children: [
      {
        path: '',
        pathMatch: 'full',
        redirectTo: 'dashboard',
      },
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./operator-dashboard/operator-dashboard.component').then(
            m => m.OperatorDashboardComponent,
          ),
        canActivate: [authGuard, permissionGuard],
        data: { requiredPolicy: 'TransFlow.OperatorDashboard' },
      },
      {
        path: 'pricing',
        loadComponent: () =>
          import('@trans-flow/pricing').then(m => m.PricingWizardComponent),
        canActivate: [authGuard, permissionGuard],
        data: { requiredPolicy: 'Pricing.Matrix' },
      },
      {
        path: 'pricing-matrix',
        loadComponent: () =>
          import('@trans-flow/pricing').then(m => m.PricingMatrixPageComponent),
        canActivate: [authGuard, permissionGuard],
        data: { requiredPolicy: 'Pricing.Matrix' },
      },
      {
        path: 'refund-policies',
        loadComponent: () =>
          import('@trans-flow/pricing').then(m => m.RefundPoliciesComponent),
        canActivate: [authGuard, permissionGuard],
        data: { requiredPolicy: 'Pricing.RefundPolicies' },
      },
      {
        path: 'pos',
        loadComponent: () =>
          import('@trans-flow/bookings').then(m => m.PosComponent),
        canActivate: [authGuard, permissionGuard],
        data: { requiredPolicy: 'Bookings.Pos' },
      },
      {
        path: 'bookings',
        loadComponent: () =>
          import('@trans-flow/bookings').then(m => m.BookingsListComponent),
        canActivate: [authGuard, permissionGuard],
        data: { requiredPolicy: 'Bookings.Tickets' },
      },
      {
        path: 'quotes',
        loadComponent: () =>
          import('@trans-flow/bookings').then(m => m.RentalQuotesComponent),
        canActivate: [authGuard, permissionGuard],
        data: { requiredPolicy: 'Bookings.Quotes' },
      },
      {
        path: 'fleet',
        loadComponent: () =>
          import('@trans-flow/fleet').then(m => m.VehiclesComponent),
        canActivate: [authGuard, permissionGuard],
        data: { requiredPolicy: 'Fleet.Vehicles' },
      },
      {
        path: 'drivers',
        loadComponent: () =>
          import('@trans-flow/fleet').then(m => m.DriversComponent),
        canActivate: [authGuard, permissionGuard],
        data: { requiredPolicy: 'Fleet.Drivers' },
      },
      {
        path: '',
        loadChildren: () => import('@trans-flow/operations').then(m => m.operationsRoutes),
      },
    ],
  },
];
