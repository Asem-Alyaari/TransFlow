import { eLayoutType, RoutesService } from '@abp/ng.core';
import { inject, provideAppInitializer } from '@angular/core';
import { ePricingRouteNames } from '../enums/route-names';

export const PRICING_ROUTE_PROVIDERS = [
  provideAppInitializer(() => {
    configureRoutes();
  }),
];

export function configureRoutes() {
  const routesService = inject(RoutesService);
  routesService.add([
    {
      path: '/operator/pricing',
      name: ePricingRouteNames.Pricing,
      parentName: 'Operations::Menu:Operator',
      iconClass: 'fas fa-tags',
      layout: eLayoutType.application,
      order: 5,
      requiredPolicy: 'Pricing.Matrix',
    },
    {
      path: '/operator/pricing-matrix',
      name: ePricingRouteNames.PricingMatrix,
      parentName: 'Operations::Menu:Operator',
      iconClass: 'fas fa-th',
      layout: eLayoutType.application,
      order: 6,
      requiredPolicy: 'Pricing.Matrix',
    },
    {
      path: '/operator/refund-policies',
      name: ePricingRouteNames.RefundPolicies,
      parentName: 'Operations::Menu:Operator',
      iconClass: 'fas fa-undo-alt',
      layout: eLayoutType.application,
      order: 7,
      requiredPolicy: 'Pricing.RefundPolicies',
    },
  ]);
}
