import { authGuard, permissionGuard, RouterOutletComponent } from '@abp/ng.core';
import { Routes } from '@angular/router';
import { CountriesCitiesComponent } from './components/countries-cities/countries-cities.component';
import { CurrenciesComponent } from './components/currencies/currencies.component';
import { PricingTiersComponent } from './components/pricing-tiers/pricing-tiers.component';

export const setupRoutes: Routes = [
  {
    path: '',
    component: RouterOutletComponent,
    canActivate: [authGuard],
    children: [
      {
        path: '',
        redirectTo: 'pricing-tiers',
        pathMatch: 'full',
      },
      {
        path: 'pricing-tiers',
        component: PricingTiersComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'TransFlow.PricingTiers',
        },
      },
      {
        path: 'currencies',
        component: CurrenciesComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'TransFlow.Currencies',
        },
      },
      {
        path: 'countries-cities',
        component: CountriesCitiesComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'TransFlow.CountriesAndCities',
        },
      },
    ],
  },
];
