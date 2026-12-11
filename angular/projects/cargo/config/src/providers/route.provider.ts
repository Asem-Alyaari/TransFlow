import { eLayoutType, RoutesService } from '@abp/ng.core';
import { inject, provideAppInitializer } from '@angular/core';
import { eCargoRouteNames } from '../enums/route-names';

export const CARGO_ROUTE_PROVIDERS = [
  provideAppInitializer(() => {
    configureRoutes();
  }),
];

export function configureRoutes() {
  const routesService = inject(RoutesService);
  routesService.add([
    {
      path: '/operator/cargo/new',
      name: eCargoRouteNames.NewParcel,
      parentName: '::Menu:CargoGroup',
      iconClass: 'fas fa-box',
      layout: eLayoutType.application,
      order: 1,
      requiredPolicy: 'Cargo.Parcels.Create',
    },
    {
      path: '/operator/cargo/parcels',
      name: eCargoRouteNames.Parcels,
      parentName: '::Menu:CargoGroup',
      iconClass: 'fas fa-truck-loading',
      layout: eLayoutType.application,
      order: 2,
      requiredPolicy: 'Cargo.Parcels',
    },
    {
      path: '/operator/cargo/manifest',
      name: eCargoRouteNames.CargoManifest,
      parentName: '::Menu:CargoGroup',
      iconClass: 'fas fa-clipboard-check',
      layout: eLayoutType.application,
      order: 3,
      requiredPolicy: 'Cargo.Manifest',
    },
    {
      path: '/operator/cargo/baggage',
      name: eCargoRouteNames.Baggage,
      parentName: '::Menu:CargoGroup',
      iconClass: 'fas fa-suitcase-rolling',
      layout: eLayoutType.application,
      order: 4,
      requiredPolicy: 'Cargo.Baggage',
    },
    {
      path: '/operator/cargo/tariffs',
      name: eCargoRouteNames.CargoTariffs,
      parentName: '::Menu:CargoGroup',
      iconClass: 'fas fa-sliders-h',
      layout: eLayoutType.application,
      order: 5,
      requiredPolicy: 'Cargo.Tariffs',
    },
  ]);
}
