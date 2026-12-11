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
      path: '/operator/fleet/vehicle-types',
      name: eFleetRouteNames.VehicleTypes,
      parentName: '::Menu:FleetGroup',
      iconClass: 'fas fa-tags',
      layout: eLayoutType.application,
      order: 1,
      requiredPolicy: 'Fleet.VehicleTypes',
    },
    {
      path: '/operator/fleet/vehicle-services',
      name: eFleetRouteNames.VehicleServices,
      parentName: '::Menu:FleetGroup',
      iconClass: 'fas fa-concierge-bell',
      layout: eLayoutType.application,
      order: 2,
      requiredPolicy: 'Fleet.VehicleServices',
    },
    {
      path: '/operator/fleet/vehicle-groups',
      name: eFleetRouteNames.VehicleGroups,
      parentName: '::Menu:FleetGroup',
      iconClass: 'fas fa-layer-group',
      layout: eLayoutType.application,
      order: 3,
      requiredPolicy: 'Fleet.VehicleGroups',
    },
    {
      path: '/operator/fleet',
      name: eFleetRouteNames.Vehicles,
      parentName: '::Menu:FleetGroup',
      iconClass: 'fas fa-bus',
      layout: eLayoutType.application,
      order: 4,
      requiredPolicy: 'Fleet.Vehicles',
    },
    {
      path: '/operator/drivers',
      name: eFleetRouteNames.Drivers,
      parentName: '::Menu:FleetGroup',
      iconClass: 'fas fa-id-card',
      layout: eLayoutType.application,
      order: 5,
      requiredPolicy: 'Fleet.Drivers',
    },
  ]);
}
