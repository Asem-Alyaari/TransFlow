import { authGuard, permissionGuard, RouterOutletComponent } from '@abp/ng.core';
import { Routes } from '@angular/router';
import { DriversComponent } from './components/drivers/drivers.component';
import { VehicleGroupsComponent } from './components/vehicle-groups/vehicle-groups.component';
import { VehicleServicesComponent } from './components/vehicle-services/vehicle-services.component';
import { VehicleTypesComponent } from './components/vehicle-types/vehicle-types.component';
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
        path: 'vehicle-types',
        component: VehicleTypesComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'Fleet.VehicleTypes',
        },
      },
      {
        path: 'vehicle-services',
        component: VehicleServicesComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'Fleet.VehicleServices',
        },
      },
      {
        path: 'vehicle-groups',
        component: VehicleGroupsComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'Fleet.VehicleGroups',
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
