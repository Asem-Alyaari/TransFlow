import { eLayoutType, RoutesService } from '@abp/ng.core';
import { inject, provideAppInitializer } from '@angular/core';
import { eSetupRouteNames } from '../enums/route-names';

export const SETUP_ROUTE_PROVIDERS = [
  provideAppInitializer(() => {
    configureRoutes();
  }),
];

export function configureRoutes() {
  const routesService = inject(RoutesService);
  routesService.add([
    {
      path: '/setup/pricing-tiers',
      name: eSetupRouteNames.PricingTiers,
      parentName: '::Menu:SetupGroup',
      iconClass: 'fas fa-tags',
      layout: eLayoutType.application,
      order: 1,
      requiredPolicy: 'TransFlow.PricingTiers',
    },
    {
      path: '/setup/currencies',
      name: eSetupRouteNames.Currencies,
      parentName: '::Menu:SetupGroup',
      iconClass: 'fas fa-dollar-sign',
      layout: eLayoutType.application,
      order: 2,
      requiredPolicy: 'TransFlow.Currencies',
    },
    {
      path: '/setup/countries-cities',
      name: eSetupRouteNames.CountriesAndCities,
      parentName: '::Menu:SetupGroup',
      iconClass: 'fas fa-globe',
      layout: eLayoutType.application,
      order: 3,
      requiredPolicy: 'TransFlow.CountriesAndCities',
    },
  ]);
}
