import { authGuard, permissionGuard, RouterOutletComponent } from '@abp/ng.core';
import { Routes } from '@angular/router';
import { DispatchComponent } from './components/dispatch/dispatch.component';
import { ManifestComponent } from './components/manifest/manifest.component';
import { RoutesComponent } from './components/routes/routes.component';
import { StationsComponent } from './components/stations/stations.component';
import { TripsComponent } from './components/trips/trips.component';

export const operationsRoutes: Routes = [
  {
    path: '',
    component: RouterOutletComponent,
    canActivate: [authGuard],
    children: [
      {
        path: '',
        pathMatch: 'full',
        redirectTo: 'dispatch',
      },
      {
        path: 'stations',
        component: StationsComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'Operations.Stations',
        },
      },
      {
        path: 'routes',
        component: RoutesComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'Operations.Routes',
        },
      },
      {
        path: 'trips',
        component: TripsComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'Operations.Trips',
        },
      },
      {
        path: 'dispatch',
        component: DispatchComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'Operations.Dispatch',
        },
      },
      {
        path: 'manifest',
        component: ManifestComponent,
        canActivate: [permissionGuard],
        data: {
          requiredPolicy: 'Operations.Manifest',
        },
      },
    ],
  },
];
