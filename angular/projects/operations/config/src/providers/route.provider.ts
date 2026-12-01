import { eLayoutType, RoutesService } from '@abp/ng.core';
import { inject, provideAppInitializer } from '@angular/core';
import { eOperationsRouteNames } from '../enums/route-names';

export const OPERATIONS_ROUTE_PROVIDERS = [
  provideAppInitializer(() => {
    configureRoutes();
  }),
];

export function configureRoutes() {
  const routesService = inject(RoutesService);
  routesService.add([
    {
      path: '/operator',
      name: eOperationsRouteNames.Operator,
      iconClass: 'fas fa-bus',
      layout: eLayoutType.application,
      order: 3,
    },
    {
      path: '/operator/routes',
      name: eOperationsRouteNames.Routes,
      parentName: eOperationsRouteNames.Operator,
      iconClass: 'fas fa-route',
      layout: eLayoutType.application,
      order: 1,
      requiredPolicy: 'Operations.Routes',
    },
    {
      path: '/operator/trips',
      name: eOperationsRouteNames.Trips,
      parentName: eOperationsRouteNames.Operator,
      iconClass: 'fas fa-calendar-alt',
      layout: eLayoutType.application,
      order: 2,
      requiredPolicy: 'Operations.Trips',
    },
    {
      path: '/operator/dispatch',
      name: eOperationsRouteNames.Dispatch,
      parentName: eOperationsRouteNames.Operator,
      iconClass: 'fas fa-tachometer-alt',
      layout: eLayoutType.application,
      order: 3,
      requiredPolicy: 'Operations.Dispatch',
    },
    {
      path: '/operator/manifest',
      name: eOperationsRouteNames.Manifest,
      parentName: eOperationsRouteNames.Operator,
      iconClass: 'fas fa-clipboard-list',
      layout: eLayoutType.application,
      order: 4,
      requiredPolicy: 'Operations.Manifest',
    },
  ]);
}
