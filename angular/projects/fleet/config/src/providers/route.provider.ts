import { eLayoutType, RoutesService } from '@abp/ng.core';
import { inject, provideAppInitializer } from '@angular/core';
import { eFleetRouteNames } from '../enums/route-names';

export const FLEET_ROUTE_PROVIDERS = [
  provideAppInitializer(() => {
    configureRoutes();
  }),
];

export function configureRoutes() {
  const routesService = inject(RoutesService);
  routesService.add([
    {
      path: '/fleet',
      name: eFleetRouteNames.Fleet,
      iconClass: 'fas fa-truck',
      layout: eLayoutType.application,
      order: 2,
    },
    {
      path: '/fleet/vehicles',
      name: eFleetRouteNames.Vehicles,
      parentName: eFleetRouteNames.Fleet,
      iconClass: 'fas fa-car',
      layout: eLayoutType.application,
      order: 1,
      requiredPolicy: 'Fleet.Vehicles',
    },
    {
      path: '/fleet/drivers',
      name: eFleetRouteNames.Drivers,
      parentName: eFleetRouteNames.Fleet,
      iconClass: 'fas fa-id-card',
      layout: eLayoutType.application,
      order: 2,
      requiredPolicy: 'Fleet.Drivers',
    },
  ]);
}
