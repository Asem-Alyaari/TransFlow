import { authGuard, permissionGuard, RouterOutletComponent } from '@abp/ng.core';
import { Routes } from '@angular/router';
import { DriversComponent } from './components/drivers/drivers.component';
import { VehiclesComponent } from './components/vehicles/vehicles.component';

export const fleetRoutes: Routes = [
  {
    path: '',
    component: RouterOutletComponent,
    canActivate: [authGuard],
    children: [
      {
        path: '',
        pathMatch: 'full',
        redirectTo: 'vehicles',
      },
      {
        path: 'vehicles',
        component: VehiclesComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'Fleet.Vehicles',
        },
      },
      {
        path: 'drivers',
        component: DriversComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'Fleet.Drivers',
        },
      },
    ],
  },
];
