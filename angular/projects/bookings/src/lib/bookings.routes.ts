import { authGuard, permissionGuard, RouterOutletComponent } from '@abp/ng.core';
import { Routes } from '@angular/router';
import { BookingsListComponent } from './components/bookings-list/bookings-list.component';
import { PosComponent } from './components/pos/pos.component';
import { RentalQuotesComponent } from './components/rental-quotes/rental-quotes.component';

export const bookingsRoutes: Routes = [
  {
    path: '',
    component: RouterOutletComponent,
    canActivate: [authGuard],
    children: [
      {
        path: 'pos',
        component: PosComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'Bookings.Pos',
        },
      },
      {
        path: 'bookings',
        component: BookingsListComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'Bookings.Tickets',
        },
      },
      {
        path: 'quotes',
        component: RentalQuotesComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'Bookings.Quotes',
        },
      },
    ],
  },
];
