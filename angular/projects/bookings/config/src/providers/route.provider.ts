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
      parentName: 'Operations::Menu:Operator',
      iconClass: 'fas fa-cash-register',
      layout: eLayoutType.application,
      order: 8,
      requiredPolicy: 'Bookings.Pos',
    },
    {
      path: '/operator/bookings',
      name: eBookingsRouteNames.Bookings,
      parentName: 'Operations::Menu:Operator',
      iconClass: 'fas fa-ticket-alt',
      layout: eLayoutType.application,
      order: 9,
      requiredPolicy: 'Bookings.Tickets',
    },
    {
      path: '/operator/quotes',
      name: eBookingsRouteNames.Quotes,
      parentName: 'Operations::Menu:Operator',
      iconClass: 'fas fa-file-invoice-dollar',
      layout: eLayoutType.application,
      order: 10,
      requiredPolicy: 'Bookings.Quotes',
    },
  ]);
}
