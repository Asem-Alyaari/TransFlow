import { RoutesService, eLayoutType } from '@abp/ng.core';
import { APP_INITIALIZER } from '@angular/core';

export const APP_ROUTE_PROVIDER = [
  { provide: APP_INITIALIZER, useFactory: configureRoutes, deps: [RoutesService], multi: true },
];

function configureRoutes(routesService: RoutesService) {
  return () => {
    routesService.add([
      {
        path: '/',
        name: '::Menu:Home',
        iconClass: 'fas fa-home',
        order: 1,
        layout: eLayoutType.application,
      },
      {
        path: '/operator/dashboard',
        name: '::Menu:OperatorDashboard',
        parentName: 'Operations::Menu:Operator',
        iconClass: 'fas fa-chart-line',
        order: 1,
        layout: eLayoutType.application,
        requiredPolicy: 'TransFlow.OperatorDashboard',
      },
      {
        name: '::Menu:OperationsGroup',
        parentName: 'Operations::Menu:Operator',
        iconClass: 'fas fa-cogs',
        order: 2,
        layout: eLayoutType.application,
      },
      {
        name: '::Menu:BookingsGroup',
        parentName: 'Operations::Menu:Operator',
        iconClass: 'fas fa-ticket-alt',
        order: 3,
        layout: eLayoutType.application,
      },
      {
        name: '::Menu:PricingGroup',
        parentName: 'Operations::Menu:Operator',
        iconClass: 'fas fa-tags',
        order: 4,
        layout: eLayoutType.application,
      },
      {
        name: '::Menu:FleetGroup',
        parentName: 'Operations::Menu:Operator',
        iconClass: 'fas fa-truck',
        order: 5,
        layout: eLayoutType.application,
      },
    ]);
  };
}
