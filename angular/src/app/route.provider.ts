import { AuthService, ConfigStateService, RoutesService, eLayoutType } from '@abp/ng.core';
import { APP_INITIALIZER } from '@angular/core';

export const APP_ROUTE_PROVIDER = [
  {
    provide: APP_INITIALIZER,
    useFactory: configureRoutes,
    deps: [RoutesService, AuthService, ConfigStateService],
    multi: true,
  },
];

function configureRoutes(
  routesService: RoutesService,
  authService: AuthService,
  configState: ConfigStateService,
) {
  return () => {
    routesService.add([
      {
        path: '/',
        name: '::Menu:Home',
        iconClass: 'fas fa-home',
        order: 1,
        layout: eLayoutType.application,
        invisible: !authService.isAuthenticated,
      },
      {
        path: '/operator/dashboard',
        name: '::Menu:OperatorDashboard',
        iconClass: 'fas fa-chart-line',
        order: 2,
        layout: eLayoutType.application,
        requiredPolicy: 'TransFlow.OperatorDashboard',
      },
      {
        name: '::Menu:OperationsGroup',
        iconClass: 'fas fa-route',
        order: 3,
        layout: eLayoutType.application,
      },
      {
        name: '::Menu:BookingsGroup',
        iconClass: 'fas fa-ticket-alt',
        order: 4,
        layout: eLayoutType.application,
      },
      {
        name: '::Menu:PricingGroup',
        iconClass: 'fas fa-tags',
        order: 5,
        layout: eLayoutType.application,
      },
      {
        name: '::Menu:FleetGroup',
        iconClass: 'fas fa-bus',
        order: 6,
        layout: eLayoutType.application,
      },
      {
        name: '::Menu:CargoGroup',
        iconClass: 'fas fa-box-open',
        order: 7,
        layout: eLayoutType.application,
      },
      {
        name: '::Menu:SetupGroup',
        iconClass: 'fas fa-cogs',
        order: 8,
        layout: eLayoutType.application,
      },
    ]);

    configState.getOne$('currentUser').subscribe(user => {
      routesService.patch('::Menu:Home', {
        invisible: !(user?.isAuthenticated && authService.isAuthenticated),
      });
    });
  };
}
