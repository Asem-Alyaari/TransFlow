import { eLayoutType, RoutesService } from '@abp/ng.core';
import { inject, provideAppInitializer } from '@angular/core';
import { eBookingsRouteNames } from '../enums/route-names';

export const BOOKINGS_ROUTE_PROVIDERS = [
  provideAppInitializer(() => {
    configureRoutes();
  }),
];

export function configureRoutes() {
  const routesService = inject(RoutesService);
  routesService.add([
    {
      path: '/operator/pos',
      name: eBookingsRouteNames.Pos,
      parentName: '::Menu:BookingsGroup',
      iconClass: 'fas fa-cash-register',
      layout: eLayoutType.application,
      order: 1,
      requiredPolicy: 'Bookings.Pos',
    },
    {
      path: '/operator/bookings',
      name: eBookingsRouteNames.Bookings,
      parentName: '::Menu:BookingsGroup',
      iconClass: 'fas fa-ticket-alt',
      layout: eLayoutType.application,
      order: 2,
      requiredPolicy: 'Bookings.Tickets',
    },
    {
      path: '/operator/quotes',
      name: eBookingsRouteNames.Quotes,
      parentName: '::Menu:BookingsGroup',
      iconClass: 'fas fa-file-invoice-dollar',
      layout: eLayoutType.application,
      order: 3,
      requiredPolicy: 'Bookings.Quotes',
    },
  ]);
}
