import { authGuard, permissionGuard, RouterOutletComponent } from '@abp/ng.core';
import { Routes } from '@angular/router';
import { PricingMatrixPageComponent } from './components/pricing-matrix-page/pricing-matrix-page.component';
import { PricingWizardComponent } from './components/pricing-wizard/pricing-wizard.component';
import { RefundPoliciesComponent } from './components/refund-policies/refund-policies.component';

export const pricingRoutes: Routes = [
  {
    path: '',
    component: RouterOutletComponent,
    canActivate: [authGuard],
    children: [
      {
        path: 'pricing',
        component: PricingWizardComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'Pricing.Matrix',
        },
      },
      {
        path: 'pricing-matrix',
        component: PricingMatrixPageComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'Pricing.Matrix',
        },
      },
      {
        path: 'refund-policies',
        component: RefundPoliciesComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'Pricing.RefundPolicies',
        },
      },
    ],
  },
];
