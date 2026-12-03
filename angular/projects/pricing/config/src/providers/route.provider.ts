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
      parentName: '::Menu:PricingGroup',
      iconClass: 'fas fa-sliders-h',
      layout: eLayoutType.application,
      order: 1,
      requiredPolicy: 'Pricing.Matrix',
    },
    {
      path: '/operator/pricing-matrix',
      name: ePricingRouteNames.PricingMatrix,
      parentName: '::Menu:PricingGroup',
      iconClass: 'fas fa-th',
      layout: eLayoutType.application,
      order: 2,
      requiredPolicy: 'Pricing.Matrix',
    },
    {
      path: '/operator/refund-policies',
      name: ePricingRouteNames.RefundPolicies,
      parentName: '::Menu:PricingGroup',
      iconClass: 'fas fa-undo-alt',
      layout: eLayoutType.application,
      order: 3,
      requiredPolicy: 'Pricing.RefundPolicies',
    },
  ]);
}
